using System.Collections.Concurrent;
using System.Threading;
using kt7_ado.Models.Students;

namespace kt7_ado.Services.Students;

public sealed class StudentStore
{
    private readonly ConcurrentDictionary<int, Student> _students = new();
    private int _nextId = 0;

    public IReadOnlyCollection<Student> GetAll() => _students.Values.OrderBy(s => s.Id).ToArray();

    public bool TryGet(int id, out Student? student) => _students.TryGetValue(id, out student);

    public Student Create(CreateStudentRequest request)
    {
        var id = Interlocked.Increment(ref _nextId);
        var student = new Student
        {
            Id = id,
            FullName = request.FullName.Trim(),
            Age = request.Age,
            Group = request.Group.Trim()
        };

        _students[id] = student;
        return student;
    }

    public bool Update(int id, UpdateStudentRequest request, out Student? updated)
    {
        updated = null;
        if (!_students.TryGetValue(id, out var existing))
            return false;

        var copy = new Student
        {
            Id = existing.Id,
            FullName = request.FullName.Trim(),
            Age = request.Age,
            Group = request.Group.Trim()
        };

        _students[id] = copy;
        updated = copy;
        return true;
    }

    public bool Delete(int id) => _students.TryRemove(id, out _);
}

