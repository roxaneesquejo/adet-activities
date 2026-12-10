using StudentManagementSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagementSystem.Services;

public interface IStudentStore
{
    IReadOnlyList<StudentModel> GetAll();
    StudentModel? Find(int studentId);
    void Add(StudentModel student);
}
    
public class InMemoryStudentStore : IStudentStore
{
    private readonly object _gate = new();
    private int _nextId = 2;
    private readonly List<StudentModel> _students = new();

    public IReadOnlyList<StudentModel> GetAll()
    {
        lock (_gate)
            return _students.Select(Copy).ToList();
    }

    public StudentModel? Find(int id)
    {
        lock (_gate)
        {
            var student = _students.FirstOrDefault(
                s => s.StudentId == id);
            return student is null ? null : Copy(student);
        }
    }

    public void Add(StudentModel student)
    {
        lock (_gate)
        {
            var saved = Copy(student);
            saved.StudentId = student.StudentId > 0 ? student.StudentId : _nextId++;
            _students.Add(saved);
            student.StudentId = saved.StudentId;
        }
    }

    private static StudentModel Copy(StudentModel student)
    => new StudentModel
    {
        StudentId = student.StudentId,
        FullName = student.FullName,
        Course = student.Course,
        YearLevel = student.YearLevel,
        Email = student.Email
    };
}
