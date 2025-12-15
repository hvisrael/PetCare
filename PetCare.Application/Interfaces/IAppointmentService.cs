using PetCare.Application.DTOs;
using PetCare.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetCare.Application.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<Appointment>> GetAllAsync();
        Task<Appointment?> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateAppointmentDto appointment);
        Task UpdateAsync(int id, UpdateAppointmentDto appointment);
        Task DeleteAsync(int id);
    }
}
