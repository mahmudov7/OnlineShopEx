using Domain.Models;

namespace Domain.Interfaces;

public interface IAppointmentRepository
{
    Task Add(Appointment appointment);
    Task<Appointment> GetById(int id);
    Task Update(Appointment appointment);
    Task Delete(int id);
    Task<List<Appointment>> GetAll();
    Task<List<Patient>> GetPatientOfDoctor(int doctorId);
    Task<List<Doctor>> GetDoctorOfPatient(int patientId);
}

