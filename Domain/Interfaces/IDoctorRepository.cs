using Domain.Models;

namespace Domain.Interfaces;

public interface IDoctorRepository
{
    Task Add(Doctor doctor);
    Task<Doctor> GetById(int id);
    Task Update(Doctor doctor);
    Task Delete(int id);
    Task<List<Doctor>> GetAll();
}
