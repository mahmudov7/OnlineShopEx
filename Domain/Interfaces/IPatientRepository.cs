using Domain.Models;

namespace Domain.Interfaces;

public interface IPatientRepository
{
    Task Add(Patient patient);
    Task<Patient> GetById(int id);
    Task Update(Patient patient);
    Task Delete(int id);
    Task<List<Patient>> GetAll();
}