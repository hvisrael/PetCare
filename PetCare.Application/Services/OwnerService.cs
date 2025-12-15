using PetCare.Application.DTOs;
using PetCare.Application.Interfaces;
using PetCare.Application.Interfaces.Repositories;
using PetCare.Domain.Entities;

namespace PetCare.Application.Services;

public class OwnerService : IOwnerService
{
    private readonly IGenericRepository<Owner> _ownerRepository;

    public OwnerService(IGenericRepository<Owner> ownerRepository)
    {
        _ownerRepository = ownerRepository;
    }

    public async Task<IEnumerable<Owner>> GetAllAsync()
        => await _ownerRepository.GetAllAsync();

    public async Task<Owner?> GetByIdAsync(int id)
        => await _ownerRepository.GetByIdAsync(id);

    public async Task<int> CreateAsync(CreateOwnerDto dto)
    {
        var owner = new Owner
        {
            FullName = dto.FullName,
            Phone = dto.Phone,
            Email = dto.Email
        };
      
        return await _ownerRepository.AddAsync(owner);
    }
    public async Task UpdateAsync(int id, UpdateOwnerDto dto)
    {
        var owner = await _ownerRepository.GetByIdAsync(id);
        if (owner == null)
            throw new InvalidOperationException($"Owner with Id {id} not found.");
        owner.FullName = dto.FullName;
        owner.Phone = dto.Phone;
        owner.Email = dto.Email;
        await _ownerRepository.UpdateAsync(owner);
    }

    public async Task DeleteAsync(int id)
        => await _ownerRepository.DeleteAsync(id);
}
