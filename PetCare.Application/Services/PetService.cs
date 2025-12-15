using PetCare.Application.DTOs;
using PetCare.Application.Interfaces;
using PetCare.Application.Interfaces.Repositories;
using PetCare.Domain.Entities;

namespace PetCare.Application.Services;

public class PetService : IPetService
{
    private readonly IGenericRepository<Pet> _petRepository;
    private readonly IGenericRepository<Owner> _ownerRepository;

    public PetService(
        IGenericRepository<Pet> petRepository,
        IGenericRepository<Owner> ownerRepository)
    {
        _petRepository = petRepository;
        _ownerRepository = ownerRepository;
    }

    public async Task<IEnumerable<PetDto>> GetAllAsync()
    {
        var pets = await _petRepository.GetAllAsync();
        var owners = (await _ownerRepository.GetAllAsync())
            .ToDictionary(o => o.Id, o => o);

        return pets.Select(p => new PetDto
        {
            Id = p.Id,
            Name = p.Name,
            Species = p.Species,
            Breed = p.Breed,
            BirthDate = p.BirthDate,
            OwnerId = p.OwnerId,
            OwnerName = owners.TryGetValue(p.OwnerId, out var owner)
                ? owner.FullName
                : string.Empty
        });
    }

    public async Task<PetDto?> GetByIdAsync(int id)
    {
        var pet = await _petRepository.GetByIdAsync(id);
        if (pet == null) return null;

        var owner = await _ownerRepository.GetByIdAsync(pet.OwnerId);

        return new PetDto
        {
            Id = pet.Id,
            Name = pet.Name,
            Species = pet.Species,
            Breed = pet.Breed,
            BirthDate = pet.BirthDate,
            OwnerId = pet.OwnerId,
            OwnerName = owner?.FullName ?? string.Empty
        };
    }

    public async Task<int> CreateAsync(CreatePetDto dto)
    {
        var pet = new Pet
        {
            Name = dto.Name,
            Species = dto.Species,
            Breed = dto.Breed,
            BirthDate = dto.BirthDate,
            OwnerId = dto.OwnerId
        };

        return await _petRepository.AddAsync(pet);
    }

    public async Task UpdateAsync(int id, UpdatePetDto dto)
    {
        var pet = await _petRepository.GetByIdAsync(id);
        if (pet == null)
            throw new InvalidOperationException($"Pet with Id {id} not found.");

        pet.Name = dto.Name;
        pet.Species = dto.Species;
        pet.Breed = dto.Breed;
        pet.BirthDate = dto.BirthDate;
        pet.OwnerId = dto.OwnerId;

        await _petRepository.UpdateAsync(pet);
    }

    public async Task DeleteAsync(int id)
    {
        await _petRepository.DeleteAsync(id);
    }
}
