namespace kt7_ado.Models.Students;

public sealed record CreateStudentRequest(string FullName, int Age, string Group);

public sealed record UpdateStudentRequest(string FullName, int Age, string Group);

