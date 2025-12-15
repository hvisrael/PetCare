using PetCare.Application.DTOs;
using PetCare.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetCare.Application.Interfaces
{
    public interface IOwnerService
    {
        Task<IEnumerable<Owner>> GetAllAsync();
        Task<Owner?> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateOwnerDto owner);
        Task UpdateAsync(int id, UpdateOwnerDto owner);
        Task DeleteAsync(int id);
    }
}
