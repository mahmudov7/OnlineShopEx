using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class PatientRepository : IPatientRepository
{
    public async Task Add(Patient patient)
    {
        using var con = Database.Connection();

        string sql = @"insert into patients (name, phone, diag) values (@Name, @Phone, @Diag)";

        await con.ExecuteAsync(sql, patient);
    }

    public async Task<Patient> GetById(int id)
    {
        using var con = Database.Connection();

        string sql = "select * from patients where id = @Id";

        return await con.QueryFirstAsync<Patient>(sql, new { Id = id });
    }

    public async Task Update(Patient patient)
    {
        using var con = Database.Connection();

        string sql = "update patients set name = @Name, phone = @Phone, diag = @Diag where id = @Id";

        await con.ExecuteAsync(sql, patient);
    }

    public async Task Delete(int id)
    {
        using var con = Database.Connection();

        string sql = "delete from patients where id = @Id";

        await con.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<List<Patient>> GetAll()
    {
        using var con = Database.Connection();

        string sql = "select * from patients";

        var result = await con.QueryAsync<Patient>(sql);

        return result.ToList();
    }
}