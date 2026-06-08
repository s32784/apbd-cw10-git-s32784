using Tutorial10.Models;

namespace Tutorial10.Services;

public class StateContainer
{
    private readonly List<StudentDto> _observedStudents = new();

    public IReadOnlyList<StudentDto> ObservedStudents => _observedStudents.AsReadOnly();

    public event Action? OnChange;

    public void AddObserved(StudentDto student)
    {
        if (_observedStudents.All(s => s.Id != student.Id))
        {
            _observedStudents.Add(student);
            NotifyStateChanged();
        }
    }

    public void RemoveObserved(int studentId)
    {
        var student = _observedStudents.FirstOrDefault(s => s.Id == studentId);
        if (student != null)
        {
            _observedStudents.Remove(student);
            NotifyStateChanged();
        }
    }

    public bool IsObserved(int studentId)
    {
        return _observedStudents.Any(s => s.Id == studentId);
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}