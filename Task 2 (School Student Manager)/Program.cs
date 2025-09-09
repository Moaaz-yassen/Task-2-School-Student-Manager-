using System;
using System.Collections.Generic;
using System.Linq;

// ===== Student =====
public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public List<Course> Courses { get; set; } = new List<Course>();

    public bool Enroll(Course course)
    {
        if (Courses.Contains(course)) return false;
        Courses.Add(course);
        return true;
    }

    public string PrintDetails()
    {
        string courseTitles = Courses.Count == 0 ? "No Courses" : string.Join(", ", Courses.Select(c => c.Title));
        return $"[Student: Id={StudentId}, Name={Name}, Age={Age}, Courses=({courseTitles})]";
    }
}

// ===== Instructor =====
public class Instructor
{
    public int InstructorId { get; set; }
    public string Name { get; set; }
    public string Specialization { get; set; }

    public string PrintDetails()
    {
        return $"[Instructor: Id={InstructorId}, Name={Name}, Specialization={Specialization}]";
    }
}

// ===== Course =====
public class Course
{
    public int CourseId { get; set; }
    public string Title { get; set; }
    public Instructor Instructor { get; set; }

    public string PrintDetails()
    {
        return $"[Course: Id={CourseId}, Title={Title}, Instructor={Instructor?.Name ?? "None"}]";
    }
}

// ===== Student Manager =====
public class SchoolStudentManager
{
    public List<Student> Students { get; set; } = new List<Student>();
    public List<Course> Courses { get; set; } = new List<Course>();
    public List<Instructor> Instructors { get; set; } = new List<Instructor>();

    public bool AddStudent(Student student)
    {
        if (Students.Any(s => s.StudentId == student.StudentId)) return false;
        Students.Add(student);
        return true;
    }

    public bool AddCourse(Course course)
    {
        if (Courses.Any(c => c.CourseId == course.CourseId)) return false;
        Courses.Add(course);
        return true;
    }

    public bool AddInstructor(Instructor instructor)
    {
        if (Instructors.Any(i => i.InstructorId == instructor.InstructorId)) return false;
        Instructors.Add(instructor);
        return true;
    }

    public Student FindStudent(int studentId) => Students.FirstOrDefault(s => s.StudentId == studentId);
    public Course FindCourse(int courseId) => Courses.FirstOrDefault(c => c.CourseId == courseId);
    public Instructor FindInstructor(int instructorId) => Instructors.FirstOrDefault(i => i.InstructorId == instructorId);

    public bool EnrollStudentInCourse(int studentId, int courseId)
    {
        var student = FindStudent(studentId);
        var course = FindCourse(courseId);

        if (student == null || course == null) return false;
        return student.Enroll(course);
    }
}

// ===== Program (Main Menu) =====
class Program
{
    static void Main()
    {
        SchoolStudentManager manager = new SchoolStudentManager();
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n=== Student Management System ===");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Instructor");
            Console.WriteLine("3. Add Course");
            Console.WriteLine("4. Enroll Student in Course");
            Console.WriteLine("5. Show All Students");
            Console.WriteLine("6. Show All Courses");
            Console.WriteLine("7. Show All Instructors");
            Console.WriteLine("8. Find Student by ID");
            Console.WriteLine("9. Find Course by ID");
            Console.WriteLine("10. Exit");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Write("Enter Student ID: ");
                    int sid = int.Parse(Console.ReadLine());
                    Console.Write("Enter Name: ");
                    string sname = Console.ReadLine();
                    Console.Write("Enter Age: ");
                    int age = int.Parse(Console.ReadLine());
                    manager.AddStudent(new Student { StudentId = sid, Name = sname, Age = age });
                    Console.WriteLine("Student added.");
                    break;

                case "2":
                    Console.Write("Enter Instructor ID: ");
                    int iid = int.Parse(Console.ReadLine());
                    Console.Write("Enter Name: ");
                    string iname = Console.ReadLine();
                    Console.Write("Enter Specialization: ");
                    string spec = Console.ReadLine();
                    manager.AddInstructor(new Instructor { InstructorId = iid, Name = iname, Specialization = spec });
                    Console.WriteLine("Instructor added.");
                    break;

                case "3":
                    Console.Write("Enter Course ID: ");
                    int cid = int.Parse(Console.ReadLine());
                    Console.Write("Enter Title: ");
                    string title = Console.ReadLine();
                    Console.Write("Enter Instructor ID: ");
                    int instId = int.Parse(Console.ReadLine());
                    var instructor = manager.FindInstructor(instId);
                    manager.AddCourse(new Course { CourseId = cid, Title = title, Instructor = instructor });
                    Console.WriteLine("Course added.");
                    break;

                case "4":
                    Console.Write("Enter Student ID: ");
                    int esid = int.Parse(Console.ReadLine());
                    Console.Write("Enter Course ID: ");
                    int ecid = int.Parse(Console.ReadLine());
                    if (manager.EnrollStudentInCourse(esid, ecid))
                        Console.WriteLine("Student enrolled.");
                    else
                        Console.WriteLine("Enrollment failed.");
                    break;

                case "5":
                    foreach (var st in manager.Students) Console.WriteLine(st.PrintDetails());
                    break;

                case "6":
                    foreach (var co in manager.Courses) Console.WriteLine(co.PrintDetails());
                    break;

                case "7":
                    foreach (var ins in manager.Instructors) Console.WriteLine(ins.PrintDetails());
                    break;

                case "8":
                    Console.Write("Enter Student ID: ");
                    int fsid = int.Parse(Console.ReadLine());
                    var student = manager.FindStudent(fsid);
                    Console.WriteLine(student == null ? "Not found" : student.PrintDetails());
                    break;

                case "9":
                    Console.Write("Enter Course ID: ");
                    int fcid = int.Parse(Console.ReadLine());
                    var course = manager.FindCourse(fcid);
                    Console.WriteLine(course == null ? "Not found" : course.PrintDetails());
                    break;

                case "10":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}
