using PetCare.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetCare.Application.Interfaces
{
    public interface IVeterinaryService
    {
        Task<IEnumerable<Veterinary>> GetAllAsync();
        Task<Veterinary?> GetByIdAsync(int id);
        Task<int> CreateAsync(Veterinary veterinary);
        Task UpdateAsync(int id, Veterinary veterinary);
        Task DeleteAsync(int id);
    }
}
