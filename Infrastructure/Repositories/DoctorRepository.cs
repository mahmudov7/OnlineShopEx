using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class DoctorRepository : IDoctorRepository
{
    public async Task Add(Doctor doctor)
    {
        using var con = Database.Connection();

        string sql = "insert into doctors (name, phone, speciality) values (@Name, @Phone, @Speciality)";

        await con.ExecuteAsync(sql, doctor);
    }

    public async Task<Doctor> GetById(int id)
    {
        using var con = Database.Connection();

        string sql = "select * from doctors where id = @Id";

        return await con.QueryFirstAsync<Doctor>(sql, new { Id = id });
    }

    public async Task Update(Doctor doctor)
    {
        using var con = Database.Connection();

        string sql = "update doctors set name = @Name, phone = @Phone, speciality = @Speciality where id = @Id";

        await con.ExecuteAsync(sql, doctor);
    }

    public async Task Delete(int id)
    {
        using var con = Database.Connection();

        string sql = "delete from doctors where id = @Id";

        await con.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<List<Doctor>> GetAll()
    {
        using var con = Database.Connection();

        string sql = "select * from doctors";

        var result = await con.QueryAsync<Doctor>(sql);

        return result.ToList();
    }
}
