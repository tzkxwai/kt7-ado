namespace kt7_ado.Models.Students;

public sealed class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public int Age { get; set; }
    public string Group { get; set; } = "";
}

