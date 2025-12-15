using PetCare.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetCare.Application.Interfaces
{
    public interface IPetService
    {
        Task<IEnumerable<PetDto>> GetAllAsync();
        Task<PetDto?> GetByIdAsync(int id);
        Task<int> CreateAsync(CreatePetDto dto);
        // Estos dos son opcionales si aún no los implementas:
        Task UpdateAsync(int id,UpdatePetDto dto); // o un UpdatePetDto si lo tienes
        Task DeleteAsync(int id);
    }
}
