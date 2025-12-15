using PetCare.Application.DTOs;
using PetCare.Application.Interfaces;
using PetCare.Application.Interfaces.Repositories;
using PetCare.Domain.Entities;

namespace PetCare.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IGenericRepository<Appointment> _appointmentRepository;
    private readonly IGenericRepository<VeterinarySchedule> _scheduleRepository;
    public AppointmentService(IGenericRepository<Appointment> appointmentRepository, IGenericRepository<VeterinarySchedule> scheduleRepository)
    {
        _appointmentRepository = appointmentRepository;
        _scheduleRepository = scheduleRepository;
    }


    public async Task<IEnumerable<Appointment>> GetAllAsync()
        => await _appointmentRepository.GetAllAsync();

    public async Task<Appointment?> GetByIdAsync(int id)
        => await _appointmentRepository.GetByIdAsync(id);

    public async Task<int> CreateAsync(CreateAppointmentDto dto)
    {
        var dayOfWeek = (int)dto.Date.DayOfWeek; // Sunday=0...Saturday=6
        dayOfWeek = dayOfWeek == 0 ? 7 : dayOfWeek;
        
        var schedules = await _scheduleRepository.FindAsync(s =>
        s.VeterinaryId == dto.VeterinaryId &&
        s.DayOfWeek == dayOfWeek &&
        s.IsOpen);


        var schedule = schedules.FirstOrDefault();
        if (schedule == null)
            throw new InvalidOperationException("La veterinaria no atiende ese día.");
        var time = dto.Date.TimeOfDay;
        if (time < schedule.OpenTime || time >= schedule.CloseTime)
            throw new InvalidOperationException("La hora solicitada está fuera del horario de atención.");


        var newAppointment = new Appointment
        {
            PetId = dto.PetId,
            Date = dto.Date,
            Reason = dto.Reason,
            Notes = dto.Notes,
            VeterinaryId = dto.VeterinaryId
        };
        return await _appointmentRepository.AddAsync(newAppointment);
    } 

    public async Task UpdateAsync(int id, UpdateAppointmentDto dto)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id);
        if (appointment == null)
        {
            throw new KeyNotFoundException($"Appointment with ID {id} not found.");
        }
        appointment.PetId = dto.PetId;
        appointment.Date = dto.Date;
        appointment.Reason = dto.Reason;
        appointment.Notes = dto.Notes;

        await _appointmentRepository.UpdateAsync(appointment);
    }

    public async Task DeleteAsync(int id)
        => await _appointmentRepository.DeleteAsync(id);
}
