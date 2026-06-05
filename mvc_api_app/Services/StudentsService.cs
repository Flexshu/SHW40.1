
public interface IStudentsService
{
    //CRUD
    public IEnumerable<Student> GetAllStudents();
    public Student CreateStudent(Student student);
    public Student UpdateStudent(int id, Student student);
    public Student DeleteStudent(int id);
    public Student GetStudentById(int id); 
    public IEnumerable<Student> GetStudentByName(string name);
}

public class StudentsService : IStudentsService
{
    private readonly StudentsContext _context;
    public StudentsService(StudentsContext context)
    {
        _context = context;
    }
    public Student CreateStudent(Student student)
    {
        if(student != null) 
        {             
            _context.Students.Add(student);
            _context.SaveChanges();
            return student;
        }
        throw new ArgumentNullException(nameof(student));
    }

    public Student DeleteStudent(int id)
    {
        var student = _context.Students.FirstOrDefault(x => x.Id == id);
        if (student != null) {                     
            _context.Students.Remove(student);
            _context.SaveChanges();
            return student;
        }
        throw new ArgumentNullException(nameof(student));
    }

    public IEnumerable<Student> GetAllStudents() 
        => _context.Students.ToList();

    public Student GetStudentById(int id)
    {
        var student = _context.Students.FirstOrDefault(x => x.Id == id);
        if (student != null)
        {
            return student;
        }
        throw new ArgumentNullException(nameof(student));
    }

    public IEnumerable<Student> GetStudentByName(string name)
    {
        var students = _context.Students.Where(x => x.Name.Contains(name)).ToList();
        if (students.Any())
        {
            return students;
        }
        throw new ArgumentNullException(nameof(students));
    }

    public Student UpdateStudent(int id, Student student)
    {
        var existingStudent = _context.Students.FirstOrDefault(x => x.Id == id);
        if (existingStudent != null)
        {
            existingStudent.Name = student.Name;
            existingStudent.Email = student.Email;
            _context.SaveChanges();
            return existingStudent;
        }
        throw new ArgumentNullException(nameof(student));
    }
}
