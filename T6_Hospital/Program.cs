using System;
using System.Collections.Generic;

class Patients
{
    private int medicalCardNumber;
    private string fullName;
    private int age;
    private Rooms? room;
    private Doctors? doctor;

    public int MedicalCardNumber
    {
        get { return medicalCardNumber; }
    }

    public string FullName
    {
        get { return fullName; }
    }

    public int Age
    {
        get { return age; }
    }

    public Rooms? Room
    {
        get { return room; }
    }

    public Doctors? Doctor
    {
        get { return doctor; }
    }

    public Patients(int medicalCardNumber, string fullName, int age)
    {
        this.medicalCardNumber = medicalCardNumber;
        this.fullName = fullName;
        this.age = age;
        this.room = null;
        this.doctor = null;
    }

    public void SetRoom(Rooms room)
    {
        this.room = room;
    }

    public void SetDoctor(Doctors doctor)
    {
        this.doctor = doctor;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер медкарты: " + medicalCardNumber);
        Console.WriteLine("ФИО больного: " + fullName);
        Console.WriteLine("Возраст: " + age);

        if (room == null)
        {
            Console.WriteLine("Палата: не назначена");
        }
        else
        {
            Console.WriteLine("Палата: №" + room.Number);
        }

        if (doctor == null)
        {
            Console.WriteLine("Врач: не назначен");
        }
        else
        {
            Console.WriteLine("Врач: " + doctor.FullName);
        }
    }
}

class Rooms
{
    private int number;
    private string department;
    private int capacity;

    public int Number
    {
        get { return number; }
    }

    public string Department
    {
        get { return department; }
    }

    public int Capacity
    {
        get { return capacity; }
    }

    public Rooms(int number, string department, int capacity)
    {
        this.number = number;
        this.department = department;
        this.capacity = capacity;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер палаты: " + number);
        Console.WriteLine("Отделение: " + department);
        Console.WriteLine("Количество мест: " + capacity);
    }
}

class PatState
{
    private Patients patient;
    private string diagnosis;
    private string condition;
    private double temperature;
    private int pulse;
    private DateTime checkDate;

    public Patients Patient
    {
        get { return patient; }
    }

    public string Diagnosis
    {
        get { return diagnosis; }
    }

    public string Condition
    {
        get { return condition; }
    }

    public double Temperature
    {
        get { return temperature; }
    }

    public int Pulse
    {
        get { return pulse; }
    }

    public DateTime CheckDate
    {
        get { return checkDate; }
    }

    public PatState(Patients patient, string diagnosis, string condition, double temperature, int pulse)
    {
        this.patient = patient;
        this.diagnosis = diagnosis;
        this.condition = condition;
        this.temperature = temperature;
        this.pulse = pulse;
        this.checkDate = DateTime.Now;
    }

    public void EditState(string diagnosis, string condition, double temperature, int pulse)
    {
        this.diagnosis = diagnosis;
        this.condition = condition;
        this.temperature = temperature;
        this.pulse = pulse;
        this.checkDate = DateTime.Now;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Больной: " + patient.FullName);
        Console.WriteLine("Диагноз: " + diagnosis);
        Console.WriteLine("Состояние: " + condition);
        Console.WriteLine("Температура: " + temperature);
        Console.WriteLine("Пульс: " + pulse);
        Console.WriteLine("Дата осмотра: " + checkDate.ToShortDateString());
    }
}

class Doctors
{
    private int doctorCode;
    private string fullName;
    private string specialization;

    public int DoctorCode
    {
        get { return doctorCode; }
    }

    public string FullName
    {
        get { return fullName; }
    }

    public string Specialization
    {
        get { return specialization; }
    }

    public Doctors(int doctorCode, string fullName, string specialization)
    {
        this.doctorCode = doctorCode;
        this.fullName = fullName;
        this.specialization = specialization;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Код врача: " + doctorCode);
        Console.WriteLine("ФИО врача: " + fullName);
        Console.WriteLine("Специализация: " + specialization);
    }
}

class HospitalSystem
{
    private Dictionary<int, Patients> patientsList;
    private Dictionary<int, Rooms> roomsList;
    private Dictionary<int, Doctors> doctorsList;
    private List<PatState> statesList;

    public HospitalSystem()
    {
        patientsList = new Dictionary<int, Patients>();
        roomsList = new Dictionary<int, Rooms>();
        doctorsList = new Dictionary<int, Doctors>();
        statesList = new List<PatState>();
    }

    public void AddRoom()
    {
        Console.Write("Номер палаты: ");
        int number = int.Parse(Console.ReadLine()!);

        if (roomsList.ContainsKey(number))
        {
            Console.WriteLine("Палата с таким номером уже есть.");
            return;
        }

        Console.Write("Отделение: ");
        string department = Console.ReadLine()!;

        Console.Write("Количество мест: ");
        int capacity = int.Parse(Console.ReadLine()!);

        Rooms room = new Rooms(number, department, capacity);
        roomsList.Add(number, room);

        Console.WriteLine("Палата добавлена.");
    }

    public void AddDoctor()
    {
        Console.Write("Код врача: ");
        int code = int.Parse(Console.ReadLine()!);

        if (doctorsList.ContainsKey(code))
        {
            Console.WriteLine("Врач с таким кодом уже есть.");
            return;
        }

        Console.Write("ФИО врача: ");
        string fullName = Console.ReadLine()!;

        Console.Write("Специализация: ");
        string specialization = Console.ReadLine()!;

        Doctors doctor = new Doctors(code, fullName, specialization);
        doctorsList.Add(code, doctor);

        Console.WriteLine("Врач добавлен.");
    }

    public void AddPatient()
    {
        Console.Write("Номер медкарты: ");
        int cardNumber = int.Parse(Console.ReadLine()!);

        if (patientsList.ContainsKey(cardNumber))
        {
            Console.WriteLine("Больной с такой медкартой уже есть.");
            return;
        }

        Console.Write("ФИО больного: ");
        string fullName = Console.ReadLine()!;

        Console.Write("Возраст: ");
        int age = int.Parse(Console.ReadLine()!);

        Patients patient = new Patients(cardNumber, fullName, age);

        Console.Write("Номер палаты: ");
        int roomNumber = int.Parse(Console.ReadLine()!);

        if (roomsList.ContainsKey(roomNumber))
        {
            patient.SetRoom(roomsList[roomNumber]);
        }
        else
        {
            Console.WriteLine("Палата не найдена, больной добавлен без палаты.");
        }

        Console.Write("Код врача: ");
        int doctorCode = int.Parse(Console.ReadLine()!);

        if (doctorsList.ContainsKey(doctorCode))
        {
            patient.SetDoctor(doctorsList[doctorCode]);
        }
        else
        {
            Console.WriteLine("Врач не найден, больной добавлен без врача.");
        }

        patientsList.Add(cardNumber, patient);

        Console.WriteLine("Больной добавлен.");
    }

    public void AddOrEditPatientState()
    {
        Console.Write("Номер медкарты больного: ");
        int cardNumber = int.Parse(Console.ReadLine()!);

        if (!patientsList.ContainsKey(cardNumber))
        {
            Console.WriteLine("Больной не найден.");
            return;
        }

        Console.Write("Диагноз: ");
        string diagnosis = Console.ReadLine()!;

        Console.Write("Состояние больного: ");
        string condition = Console.ReadLine()!;

        Console.Write("Температура: ");
        double temperature = double.Parse(Console.ReadLine()!);

        Console.Write("Пульс: ");
        int pulse = int.Parse(Console.ReadLine()!);

        PatState existingState = null!;

        foreach (PatState state in statesList)
        {
            if (state.Patient.MedicalCardNumber == cardNumber)
            {
                existingState = state;
                break;
            }
        }

        if (existingState == null)
        {
            PatState state = new PatState(patientsList[cardNumber], diagnosis, condition, temperature, pulse);
            statesList.Add(state);
            Console.WriteLine("Состояние больного добавлено.");
        }
        else
        {
            existingState.EditState(diagnosis, condition, temperature, pulse);
            Console.WriteLine("Состояние больного изменено.");
        }
    }

    public void ShowPatientInfo()
    {
        Console.Write("Номер медкарты: ");
        int cardNumber = int.Parse(Console.ReadLine()!);

        if (!patientsList.ContainsKey(cardNumber))
        {
            Console.WriteLine("Больной не найден.");
            return;
        }

        patientsList[cardNumber].PrintInfo();
    }

    public void ShowPatientState()
    {
        Console.Write("Номер медкарты больного: ");
        int cardNumber = int.Parse(Console.ReadLine()!);

        if (!patientsList.ContainsKey(cardNumber))
        {
            Console.WriteLine("Больной не найден.");
            return;
        }

        bool found = false;

        foreach (PatState state in statesList)
        {
            if (state.Patient.MedicalCardNumber == cardNumber)
            {
                state.PrintInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Параметры состояния для больного пока не добавлены.");
        }
    }

    public void CountPatientsInRoom()
    {
        Console.Write("Номер палаты: ");
        int roomNumber = int.Parse(Console.ReadLine()!);

        if (!roomsList.ContainsKey(roomNumber))
        {
            Console.WriteLine("Палата не найдена.");
            return;
        }

        int count = 0;

        foreach (Patients patient in patientsList.Values)
        {
            if (patient.Room != null && patient.Room.Number == roomNumber)
            {
                count++;
            }
        }

        Console.WriteLine("Количество больных в палате №" + roomNumber + ": " + count);
    }

    public void CountPatientsByDoctor()
    {
        Console.Write("Код врача: ");
        int doctorCode = int.Parse(Console.ReadLine()!);

        if (!doctorsList.ContainsKey(doctorCode))
        {
            Console.WriteLine("Врач не найден.");
            return;
        }

        int count = 0;

        foreach (Patients patient in patientsList.Values)
        {
            if (patient.Doctor != null && patient.Doctor.DoctorCode == doctorCode)
            {
                count++;
            }
        }

        Console.WriteLine("Количество больных у врача " + doctorsList[doctorCode].FullName + ": " + count);
    }

    public void ShowRoomInfo()
    {
        Console.Write("Номер палаты: ");
        int roomNumber = int.Parse(Console.ReadLine()!);

        if (!roomsList.ContainsKey(roomNumber))
        {
            Console.WriteLine("Палата не найдена.");
            return;
        }

        roomsList[roomNumber].PrintInfo();
    }

    public void ShowDoctorInfo()
    {
        Console.Write("Код врача: ");
        int doctorCode = int.Parse(Console.ReadLine()!);

        if (!doctorsList.ContainsKey(doctorCode))
        {
            Console.WriteLine("Врач не найден.");
            return;
        }

        doctorsList[doctorCode].PrintInfo();
    }

    public void ShowAllPatients()
    {
        if (patientsList.Count == 0)
        {
            Console.WriteLine("Список больных пуст.");
            return;
        }

        foreach (Patients patient in patientsList.Values)
        {
            Console.WriteLine("----------------");
            patient.PrintInfo();
        }
    }
}

class Program
{
    static void Main()
    {
        HospitalSystem system = new HospitalSystem();
        int menu;

        do
        {
            Console.WriteLine();
            Console.WriteLine("Меню журнала учета больных");
            Console.WriteLine("1 - добавить палату");
            Console.WriteLine("2 - добавить врача");
            Console.WriteLine("3 - добавить больного");
            Console.WriteLine("4 - добавить или изменить состояние больного");
            Console.WriteLine("5 - посмотреть больного");
            Console.WriteLine("6 - посмотреть состояние больного");
            Console.WriteLine("7 - количество больных в палате");
            Console.WriteLine("8 - количество больных у врача");
            Console.WriteLine("9 - посмотреть палату");
            Console.WriteLine("10 - посмотреть врача");
            Console.WriteLine("11 - список больных");
            Console.WriteLine("0 - завершить работу");
            Console.Write("Введите номер пункта: ");

            menu = int.Parse(Console.ReadLine()!);
            Console.WriteLine();

            switch (menu)
            {
                case 1:
                    system.AddRoom();
                    break;

                case 2:
                    system.AddDoctor();
                    break;

                case 3:
                    system.AddPatient();
                    break;

                case 4:
                    system.AddOrEditPatientState();
                    break;

                case 5:
                    system.ShowPatientInfo();
                    break;

                case 6:
                    system.ShowPatientState();
                    break;

                case 7:
                    system.CountPatientsInRoom();
                    break;

                case 8:
                    system.CountPatientsByDoctor();
                    break;

                case 9:
                    system.ShowRoomInfo();
                    break;

                case 10:
                    system.ShowDoctorInfo();
                    break;

                case 11:
                    system.ShowAllPatients();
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