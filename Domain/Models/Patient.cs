namespace Domain.Models;

public class Patient
{
    public int Id{get;set;}
    public string Name{get;set;}=null!;
    public string Phone{get;set;}=null!;
    public string Diag{get;set;}=null!;
}
