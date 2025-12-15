using PetCare.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetCare.Application.Interfaces
{
    public interface IVeterinaryScheduleService
    {
        Task<IEnumerable<VeterinarySchedule>> GetByVeterinaryAsync(int veterinaryId);
        Task<int> CreateAsync(VeterinarySchedule schedule);
        Task UpdateAsync(int id, VeterinarySchedule schedule);
        Task DeleteAsync(int id);
    }
}
