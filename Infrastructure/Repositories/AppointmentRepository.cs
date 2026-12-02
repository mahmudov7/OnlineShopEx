using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    public async Task Add(Appointment appointment)
    {
        using var con = Database.Connection();

        string sql = "insert into appointment (docid, patid, regtime) values (@DocId, @PatId, @RegTime)";

        await con.ExecuteAsync(sql, appointment);
    }

    public async Task<Appointment> GetById(int id)
    {
        using var con = Database.Connection();

        string sql = "select * from appointments where id = @Id";

        return await con.QueryFirstAsync<Appointment>(sql, new { Id = id });
    }

    public async Task Update(Appointment appointment)
    {
        using var con = Database.Connection();

        string sql = @"update appointments set docid = @DocId, patid = @PatId, regtime = @RegTime where id = @Id";

        await con.ExecuteAsync(sql, appointment);
    }

    public async Task Delete(int id)
    {
        using var con = Database.Connection();

        string sql = "delete from appointments where id = @Id";

        await con.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<List<Appointment>> GetAll()
    {
        using var con = Database.Connection();

        string sql = "select * from appointments";

        var result = await con.QueryAsync<Appointment>(sql);

        return result.ToList();
    }

    public async Task<List<Patient>> GetPatientOfDoctor(int doctorId)
    {
        using var con = Database.Connection();

        string sql = "select p.* from patients p join appointments a on p.id = a.patid where a.docid = @DoctorId";

        var result = await con.QueryAsync<Patient>(sql, new { DoctorId = doctorId });

        return result.ToList();
    }

    public async Task<List<Doctor>> GetDoctorOfPatient(int patientId)
    {
        using var con = Database.Connection();

        string sql = "select d.* from doctors d join appointments a ON d.id = a.docid where a.patid = @PatientId";

        var result = await con.QueryAsync<Doctor>(sql, new { PatientId = patientId });

        return result.ToList();
    }
}