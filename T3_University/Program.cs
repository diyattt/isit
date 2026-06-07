using System;
using System.Collections.Generic;

class Students
{
    private int studentNumber;
    private string fullName;
    private Groups? group;

    public int StudentNumber
    {
        get { return studentNumber; }
    }

    public string FullName
    {
        get { return fullName; }
    }

    public Groups? Group
    {
        get { return group; }
    }

    public Students(int studentNumber, string fullName)
    {
        this.studentNumber = studentNumber;
        this.fullName = fullName;
        this.group = null;
    }

    public void SetGroup(Groups group)
    {
        this.group = group;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер студента: " + studentNumber);
        Console.WriteLine("ФИО: " + fullName);

        if (group == null)
        {
            Console.WriteLine("Группа: не назначена");
        }
        else
        {
            Console.WriteLine("Группа: " + group.Name);
        }
    }
}

class Groups
{
    private string name;
    private string faculty;

    public string Name
    {
        get { return name; }
    }

    public string Faculty
    {
        get { return faculty; }
    }

    public Groups(string name, string faculty)
    {
        this.name = name;
        this.faculty = faculty;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Группа: " + name);
        Console.WriteLine("Факультет: " + faculty);
    }
}

class Courses
{
    private int code;
    private string name;
    private string teacher;

    public int Code
    {
        get { return code; }
    }

    public string Name
    {
        get { return name; }
    }

    public string Teacher
    {
        get { return teacher; }
    }

    public Courses(int code, string name, string teacher)
    {
        this.code = code;
        this.name = name;
        this.teacher = teacher;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Код предмета: " + code);
        Console.WriteLine("Название: " + name);
        Console.WriteLine("Преподаватель: " + teacher);
    }
}

class Progress
{
    private Students student;
    private Courses course;
    private int grade;

    public Students Student
    {
        get { return student; }
    }

    public Courses Course
    {
        get { return course; }
    }

    public int Grade
    {
        get { return grade; }
    }

    public Progress(Students student, Courses course, int grade)
    {
        this.student = student;
        this.course = course;
        this.grade = grade;
    }

    public void EditGrade(int grade)
    {
        this.grade = grade;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Студент: " + student.FullName);
        Console.WriteLine("Предмет: " + course.Name);
        Console.WriteLine("Оценка: " + grade);
    }
}

class UniversitySystem
{
    private Dictionary<int, Students> studentsList;
    private Dictionary<string, Groups> groupsList;
    private Dictionary<int, Courses> coursesList;
    private List<Progress> progressList;

    public UniversitySystem()
    {
        studentsList = new Dictionary<int, Students>();
        groupsList = new Dictionary<string, Groups>();
        coursesList = new Dictionary<int, Courses>();
        progressList = new List<Progress>();
    }

    public void AddGroup()
    {
        Console.Write("Название группы: ");
        string name = Console.ReadLine()!;

        if (groupsList.ContainsKey(name))
        {
            Console.WriteLine("Такая группа уже есть.");
            return;
        }

        Console.Write("Факультет: ");
        string faculty = Console.ReadLine()!;

        Groups group = new Groups(name, faculty);
        groupsList.Add(name, group);

        Console.WriteLine("Группа добавлена.");
    }

    public void AddStudent()
    {
        Console.Write("Номер студента: ");
        int number = int.Parse(Console.ReadLine()!);

        if (studentsList.ContainsKey(number))
        {
            Console.WriteLine("Студент с таким номером уже есть.");
            return;
        }

        Console.Write("ФИО студента: ");
        string fullName = Console.ReadLine()!;

        Students student = new Students(number, fullName);

        Console.Write("Введите группу студента: ");
        string groupName = Console.ReadLine()!;

        if (groupsList.ContainsKey(groupName))
        {
            student.SetGroup(groupsList[groupName]);
        }
        else
        {
            Console.WriteLine("Группа не найдена, студент добавлен без группы.");
        }

        studentsList.Add(number, student);

        Console.WriteLine("Студент добавлен.");
    }

    public void AddCourse()
    {
        Console.Write("Код предмета: ");
        int code = int.Parse(Console.ReadLine()!);

        if (coursesList.ContainsKey(code))
        {
            Console.WriteLine("Предмет с таким кодом уже есть.");
            return;
        }

        Console.Write("Название предмета: ");
        string name = Console.ReadLine()!;

        Console.Write("Преподаватель: ");
        string teacher = Console.ReadLine()!;

        Courses course = new Courses(code, name, teacher);
        coursesList.Add(code, course);

        Console.WriteLine("Предмет добавлен.");
    }

    public void AddOrEditProgress()
    {
        Console.Write("Номер студента: ");
        int studentNumber = int.Parse(Console.ReadLine()!);

        if (!studentsList.ContainsKey(studentNumber))
        {
            Console.WriteLine("Студент не найден.");
            return;
        }

        Console.Write("Код предмета: ");
        int courseCode = int.Parse(Console.ReadLine()!);

        if (!coursesList.ContainsKey(courseCode))
        {
            Console.WriteLine("Предмет не найден.");
            return;
        }

        Console.Write("Оценка: ");
        int grade = int.Parse(Console.ReadLine()!);

        if (grade < 2 || grade > 5)
        {
            Console.WriteLine("Оценка должна быть от 2 до 5.");
            return;
        }

        Progress existingProgress = null!;

        foreach (Progress item in progressList)
        {
            if (item.Student.StudentNumber == studentNumber && item.Course.Code == courseCode)
            {
                existingProgress = item;
                break;
            }
        }

        if (existingProgress == null)
        {
            Progress progress = new Progress(studentsList[studentNumber], coursesList[courseCode], grade);
            progressList.Add(progress);
            Console.WriteLine("Оценка добавлена.");
        }
        else
        {
            existingProgress.EditGrade(grade);
            Console.WriteLine("Оценка изменена.");
        }
    }

    public void ShowStudentInfo()
    {
        Console.Write("Номер студента: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!studentsList.ContainsKey(number))
        {
            Console.WriteLine("Студент не найден.");
            return;
        }

        Students student = studentsList[number];

        student.PrintInfo();

        Console.WriteLine();
        Console.WriteLine("Успеваемость студента:");

        bool found = false;

        foreach (Progress item in progressList)
        {
            if (item.Student.StudentNumber == number)
            {
                Console.WriteLine("----------------");
                item.PrintInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Оценок пока нет.");
        }
    }

    public void ShowGroupInfo()
    {
        Console.Write("Название группы: ");
        string groupName = Console.ReadLine()!;

        if (!groupsList.ContainsKey(groupName))
        {
            Console.WriteLine("Группа не найдена.");
            return;
        }

        groupsList[groupName].PrintInfo();

        Console.WriteLine();
        Console.WriteLine("Студенты группы:");

        bool found = false;

        foreach (Students student in studentsList.Values)
        {
            if (student.Group != null && student.Group.Name == groupName)
            {
                Console.WriteLine("----------------");
                student.PrintInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("В группе пока нет студентов.");
        }
    }

    public void ShowCourseInfo()
    {
        Console.Write("Код предмета: ");
        int code = int.Parse(Console.ReadLine()!);

        if (!coursesList.ContainsKey(code))
        {
            Console.WriteLine("Предмет не найден.");
            return;
        }

        coursesList[code].PrintInfo();
    }

    public void ShowStudentAverage()
    {
        Console.Write("Номер студента: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!studentsList.ContainsKey(number))
        {
            Console.WriteLine("Студент не найден.");
            return;
        }

        int sum = 0;
        int count = 0;

        foreach (Progress item in progressList)
        {
            if (item.Student.StudentNumber == number)
            {
                sum += item.Grade;
                count++;
            }
        }

        if (count == 0)
        {
            Console.WriteLine("У студента пока нет оценок.");
            return;
        }

        double average = (double)sum / count;

        Console.WriteLine("Средняя оценка студента: " + average.ToString("0.00"));
    }

    public void ShowGroupAverage()
    {
        Console.Write("Название группы: ");
        string groupName = Console.ReadLine()!;

        if (!groupsList.ContainsKey(groupName))
        {
            Console.WriteLine("Группа не найдена.");
            return;
        }

        int sum = 0;
        int count = 0;

        foreach (Progress item in progressList)
        {
            if (item.Student.Group != null && item.Student.Group.Name == groupName)
            {
                sum += item.Grade;
                count++;
            }
        }

        if (count == 0)
        {
            Console.WriteLine("По группе пока нет оценок.");
            return;
        }

        double average = (double)sum / count;

        Console.WriteLine("Средняя оценка по группе: " + average.ToString("0.00"));
    }

    public void ShowAllStudents()
    {
        if (studentsList.Count == 0)
        {
            Console.WriteLine("Список студентов пуст.");
            return;
        }

        foreach (Students student in studentsList.Values)
        {
            Console.WriteLine("----------------");
            student.PrintInfo();
        }
    }

    public void ShowAllCourses()
    {
        if (coursesList.Count == 0)
        {
            Console.WriteLine("Список предметов пуст.");
            return;
        }

        foreach (Courses course in coursesList.Values)
        {
            Console.WriteLine("----------------");
            course.PrintInfo();
        }
    }
}

class Program
{
    static void Main()
    {
        UniversitySystem system = new UniversitySystem();
        int menu;

        do
        {
            Console.WriteLine();
            Console.WriteLine("Меню учета успеваемости");
            Console.WriteLine("1 - добавить группу");
            Console.WriteLine("2 - добавить студента");
            Console.WriteLine("3 - добавить предмет");
            Console.WriteLine("4 - добавить или изменить оценку");
            Console.WriteLine("5 - посмотреть студента");
            Console.WriteLine("6 - посмотреть группу");
            Console.WriteLine("7 - посмотреть предмет");
            Console.WriteLine("8 - средняя оценка студента");
            Console.WriteLine("9 - средняя оценка группы");
            Console.WriteLine("10 - список студентов");
            Console.WriteLine("11 - список предметов");
            Console.WriteLine("0 - завершить работу");
            Console.Write("Введите номер пункта: ");

            menu = int.Parse(Console.ReadLine()!);
            Console.WriteLine();

            switch (menu)
            {
                case 1:
                    system.AddGroup();
                    break;

                case 2:
                    system.AddStudent();
                    break;

                case 3:
                    system.AddCourse();
                    break;

                case 4:
                    system.AddOrEditProgress();
                    break;

                case 5:
                    system.ShowStudentInfo();
                    break;

                case 6:
                    system.ShowGroupInfo();
                    break;

                case 7:
                    system.ShowCourseInfo();
                    break;

                case 8:
                    system.ShowStudentAverage();
                    break;

                case 9:
                    system.ShowGroupAverage();
                    break;

                case 10:
                    system.ShowAllStudents();
                    break;

                case 11:
                    system.ShowAllCourses();
                    break;

                case 0:
                    Console.WriteLine("Работа завершена.");
                    break;

                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }

        } while (menu != 0);
    }
}