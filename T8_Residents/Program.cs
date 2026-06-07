using System;
using System.Collections.Generic;

class People
{
    private int passportNumber;
    private string fullName;
    private int age;
    private string phone;

    public int PassportNumber
    {
        get { return passportNumber; }
    }

    public string FullName
    {
        get { return fullName; }
    }

    public int Age
    {
        get { return age; }
    }

    public string Phone
    {
        get { return phone; }
    }

    public People(int passportNumber, string fullName, int age, string phone)
    {
        this.passportNumber = passportNumber;
        this.fullName = fullName;
        this.age = age;
        this.phone = phone;
    }

    public void EditInfo(string fullName, int age, string phone)
    {
        this.fullName = fullName;
        this.age = age;
        this.phone = phone;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер паспорта: " + passportNumber);
        Console.WriteLine("ФИО: " + fullName);
        Console.WriteLine("Возраст: " + age);
        Console.WriteLine("Телефон: " + phone);
    }
}

class Flats
{
    private int number;
    private int floor;
    private double area;
    private int roomsCount;

    public int Number
    {
        get { return number; }
    }

    public int Floor
    {
        get { return floor; }
    }

    public double Area
    {
        get { return area; }
    }

    public int RoomsCount
    {
        get { return roomsCount; }
    }

    public Flats(int number, int floor, double area, int roomsCount)
    {
        this.number = number;
        this.floor = floor;
        this.area = area;
        this.roomsCount = roomsCount;
    }

    public void EditInfo(int floor, double area, int roomsCount)
    {
        this.floor = floor;
        this.area = area;
        this.roomsCount = roomsCount;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер квартиры: " + number);
        Console.WriteLine("Этаж: " + floor);
        Console.WriteLine("Площадь: " + area);
        Console.WriteLine("Количество комнат: " + roomsCount);
    }
}

class Setting
{
    private People person;
    private Flats flat;
    private DateTime dateIn;
    private DateTime? dateOut;
    private bool isActive;

    public People Person
    {
        get { return person; }
    }

    public Flats Flat
    {
        get { return flat; }
    }

    public DateTime DateIn
    {
        get { return dateIn; }
    }

    public DateTime? DateOut
    {
        get { return dateOut; }
    }

    public bool IsActive
    {
        get { return isActive; }
    }

    public Setting(People person, Flats flat)
    {
        this.person = person;
        this.flat = flat;
        this.dateIn = DateTime.Now;
        this.dateOut = null;
        this.isActive = true;
    }

    public void MoveOut()
    {
        dateOut = DateTime.Now;
        isActive = false;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Жилец: " + person.FullName);
        Console.WriteLine("Квартира: №" + flat.Number);
        Console.WriteLine("Дата вселения: " + dateIn.ToShortDateString());

        if (isActive)
        {
            Console.WriteLine("Статус: проживает");
        }
        else
        {
            Console.WriteLine("Дата выселения: " + dateOut);
            Console.WriteLine("Статус: выселен");
        }
    }
}

class Bills
{
    private int billNumber;
    private Flats flat;
    private string period;
    private decimal amount;
    private bool isPaid;

    public int BillNumber
    {
        get { return billNumber; }
    }

    public Flats Flat
    {
        get { return flat; }
    }

    public string Period
    {
        get { return period; }
    }

    public decimal Amount
    {
        get { return amount; }
    }

    public bool IsPaid
    {
        get { return isPaid; }
    }

    public Bills(int billNumber, Flats flat, string period, decimal amount)
    {
        this.billNumber = billNumber;
        this.flat = flat;
        this.period = period;
        this.amount = amount;
        this.isPaid = false;
    }

    public void EditInfo(string period, decimal amount)
    {
        this.period = period;
        this.amount = amount;
    }

    public void PayBill()
    {
        isPaid = true;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер платежа: " + billNumber);
        Console.WriteLine("Квартира: №" + flat.Number);
        Console.WriteLine("Период: " + period);
        Console.WriteLine("Сумма: " + amount);

        if (isPaid)
        {
            Console.WriteLine("Статус: оплачен");
        }
        else
        {
            Console.WriteLine("Статус: не оплачен");
        }
    }
}

class ResidentsSystem
{
    private Dictionary<int, People> peopleList;
    private Dictionary<int, Flats> flatsList;
    private List<Setting> settingsList;
    private Dictionary<int, Bills> billsList;

    public ResidentsSystem()
    {
        peopleList = new Dictionary<int, People>();
        flatsList = new Dictionary<int, Flats>();
        settingsList = new List<Setting>();
        billsList = new Dictionary<int, Bills>();
    }

    public void AddPerson()
    {
        Console.Write("Номер паспорта: ");
        int passportNumber = int.Parse(Console.ReadLine()!);

        if (peopleList.ContainsKey(passportNumber))
        {
            Console.WriteLine("Человек с таким паспортом уже есть.");
            return;
        }

        Console.Write("ФИО: ");
        string fullName = Console.ReadLine()!;

        Console.Write("Возраст: ");
        int age = int.Parse(Console.ReadLine()!);

        Console.Write("Телефон: ");
        string phone = Console.ReadLine()!;

        People person = new People(passportNumber, fullName, age, phone);
        peopleList.Add(passportNumber, person);

        Console.WriteLine("Человек добавлен.");
    }

    public void AddFlat()
    {
        Console.Write("Номер квартиры: ");
        int number = int.Parse(Console.ReadLine()!);

        if (flatsList.ContainsKey(number))
        {
            Console.WriteLine("Квартира с таким номером уже есть.");
            return;
        }

        Console.Write("Этаж: ");
        int floor = int.Parse(Console.ReadLine()!);

        Console.Write("Площадь: ");
        double area = double.Parse(Console.ReadLine()!);

        Console.Write("Количество комнат: ");
        int roomsCount = int.Parse(Console.ReadLine()!);

        Flats flat = new Flats(number, floor, area, roomsCount);
        flatsList.Add(number, flat);

        Console.WriteLine("Квартира добавлена.");
    }

    public void EditPerson()
    {
        Console.Write("Номер паспорта: ");
        int passportNumber = int.Parse(Console.ReadLine()!);

        if (!peopleList.ContainsKey(passportNumber))
        {
            Console.WriteLine("Человек не найден.");
            return;
        }

        Console.Write("Новое ФИО: ");
        string fullName = Console.ReadLine()!;

        Console.Write("Новый возраст: ");
        int age = int.Parse(Console.ReadLine()!);

        Console.Write("Новый телефон: ");
        string phone = Console.ReadLine()!;

        peopleList[passportNumber].EditInfo(fullName, age, phone);

        Console.WriteLine("Данные человека изменены.");
    }

    public void EditFlat()
    {
        Console.Write("Номер квартиры: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!flatsList.ContainsKey(number))
        {
            Console.WriteLine("Квартира не найдена.");
            return;
        }

        Console.Write("Новый этаж: ");
        int floor = int.Parse(Console.ReadLine()!);

        Console.Write("Новая площадь: ");
        double area = double.Parse(Console.ReadLine()!);

        Console.Write("Новое количество комнат: ");
        int roomsCount = int.Parse(Console.ReadLine()!);

        flatsList[number].EditInfo(floor, area, roomsCount);

        Console.WriteLine("Данные квартиры изменены.");
    }

    public void MoveInPerson()
    {
        Console.Write("Номер паспорта жильца: ");
        int passportNumber = int.Parse(Console.ReadLine()!);

        if (!peopleList.ContainsKey(passportNumber))
        {
            Console.WriteLine("Человек не найден.");
            return;
        }

        Console.Write("Номер квартиры: ");
        int flatNumber = int.Parse(Console.ReadLine()!);

        if (!flatsList.ContainsKey(flatNumber))
        {
            Console.WriteLine("Квартира не найдена.");
            return;
        }

        foreach (Setting item in settingsList)
        {
            if (item.Person.PassportNumber == passportNumber && item.IsActive)
            {
                Console.WriteLine("Этот человек уже числится проживающим.");
                return;
            }
        }

        Setting setting = new Setting(peopleList[passportNumber], flatsList[flatNumber]);
        settingsList.Add(setting);

        Console.WriteLine("Вселение оформлено.");
    }

    public void MoveOutPerson()
    {
        Console.Write("Номер паспорта жильца: ");
        int passportNumber = int.Parse(Console.ReadLine()!);

        bool found = false;

        foreach (Setting item in settingsList)
        {
            if (item.Person.PassportNumber == passportNumber && item.IsActive)
            {
                item.MoveOut();
                found = true;
                Console.WriteLine("Выселение оформлено.");
                break;
            }
        }

        if (!found)
        {
            Console.WriteLine("Активное проживание для этого человека не найдено.");
        }
    }

    public void AddBill()
    {
        Console.Write("Номер платежа: ");
        int billNumber = int.Parse(Console.ReadLine()!);

        if (billsList.ContainsKey(billNumber))
        {
            Console.WriteLine("Платеж с таким номером уже есть.");
            return;
        }

        Console.Write("Номер квартиры: ");
        int flatNumber = int.Parse(Console.ReadLine()!);

        if (!flatsList.ContainsKey(flatNumber))
        {
            Console.WriteLine("Квартира не найдена.");
            return;
        }

        Console.Write("Период оплаты: ");
        string period = Console.ReadLine()!;

        Console.Write("Сумма платежа: ");
        decimal amount = decimal.Parse(Console.ReadLine()!);

        Bills bill = new Bills(billNumber, flatsList[flatNumber], period, amount);
        billsList.Add(billNumber, bill);

        Console.WriteLine("Коммунальный платеж добавлен.");
    }

    public void EditBill()
    {
        Console.Write("Номер платежа: ");
        int billNumber = int.Parse(Console.ReadLine()!);

        if (!billsList.ContainsKey(billNumber))
        {
            Console.WriteLine("Платеж не найден.");
            return;
        }

        Console.Write("Новый период оплаты: ");
        string period = Console.ReadLine()!;

        Console.Write("Новая сумма платежа: ");
        decimal amount = decimal.Parse(Console.ReadLine()!);

        billsList[billNumber].EditInfo(period, amount);

        Console.WriteLine("Данные платежа изменены.");
    }

    public void PayBill()
    {
        Console.Write("Номер платежа: ");
        int billNumber = int.Parse(Console.ReadLine()!);

        if (!billsList.ContainsKey(billNumber))
        {
            Console.WriteLine("Платеж не найден.");
            return;
        }

        billsList[billNumber].PayBill();

        Console.WriteLine("Платеж отмечен как оплаченный.");
    }

    public void ShowPersonInfo()
    {
        Console.Write("Номер паспорта: ");
        int passportNumber = int.Parse(Console.ReadLine()!);

        if (!peopleList.ContainsKey(passportNumber))
        {
            Console.WriteLine("Человек не найден.");
            return;
        }

        peopleList[passportNumber].PrintInfo();

        Console.WriteLine();
        Console.WriteLine("История проживания:");

        bool found = false;

        foreach (Setting item in settingsList)
        {
            if (item.Person.PassportNumber == passportNumber)
            {
                Console.WriteLine("----------------");
                item.PrintInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Записей о проживании нет.");
        }
    }

    public void ShowFlatInfo()
    {
        Console.Write("Номер квартиры: ");
        int flatNumber = int.Parse(Console.ReadLine()!);

        if (!flatsList.ContainsKey(flatNumber))
        {
            Console.WriteLine("Квартира не найдена.");
            return;
        }

        flatsList[flatNumber].PrintInfo();

        Console.WriteLine();
        Console.WriteLine("Текущие жильцы:");

        bool foundPeople = false;

        foreach (Setting item in settingsList)
        {
            if (item.Flat.Number == flatNumber && item.IsActive)
            {
                Console.WriteLine("----------------");
                item.Person.PrintInfo();
                foundPeople = true;
            }
        }

        if (!foundPeople)
        {
            Console.WriteLine("В квартире сейчас нет жильцов.");
        }

        Console.WriteLine();
        Console.WriteLine("Коммунальные платежи:");

        bool foundBills = false;

        foreach (Bills bill in billsList.Values)
        {
            if (bill.Flat.Number == flatNumber)
            {
                Console.WriteLine("----------------");
                bill.PrintInfo();
                foundBills = true;
            }
        }

        if (!foundBills)
        {
            Console.WriteLine("Платежи по квартире не добавлены.");
        }
    }

    public void ShowBillInfo()
    {
        Console.Write("Номер платежа: ");
        int billNumber = int.Parse(Console.ReadLine()!);

        if (!billsList.ContainsKey(billNumber))
        {
            Console.WriteLine("Платеж не найден.");
            return;
        }

        billsList[billNumber].PrintInfo();
    }

    public void ShowTotalBills()
    {
        decimal sum = 0;

        foreach (Bills bill in billsList.Values)
        {
            sum += bill.Amount;
        }

        Console.WriteLine("Суммарные коммунальные платежи по дому: " + sum);
    }

    public void ShowAllPeople()
    {
        if (peopleList.Count == 0)
        {
            Console.WriteLine("Список людей пуст.");
            return;
        }

        foreach (People person in peopleList.Values)
        {
            Console.WriteLine("----------------");
            person.PrintInfo();
        }
    }

    public void ShowAllFlats()
    {
        if (flatsList.Count == 0)
        {
            Console.WriteLine("Список квартир пуст.");
            return;
        }

        foreach (Flats flat in flatsList.Values)
        {
            Console.WriteLine("----------------");
            flat.PrintInfo();
        }
    }

    public void ShowAllBills()
    {
        if (billsList.Count == 0)
        {
            Console.WriteLine("Список платежей пуст.");
            return;
        }

        foreach (Bills bill in billsList.Values)
        {
            Console.WriteLine("----------------");
            bill.PrintInfo();
        }
    }
}

class Program
{
    static void Main()
    {
        ResidentsSystem system = new ResidentsSystem();
        int menu;

        do
        {
            Console.WriteLine();
            Console.WriteLine("Меню учета жильцов");
            Console.WriteLine("1 - добавить человека");
            Console.WriteLine("2 - добавить квартиру");
            Console.WriteLine("3 - изменить данные человека");
            Console.WriteLine("4 - изменить данные квартиры");
            Console.WriteLine("5 - вселить человека");
            Console.WriteLine("6 - выселить человека");
            Console.WriteLine("7 - добавить коммунальный платеж");
            Console.WriteLine("8 - изменить коммунальный платеж");
            Console.WriteLine("9 - оплатить коммунальный платеж");
            Console.WriteLine("10 - посмотреть человека");
            Console.WriteLine("11 - посмотреть квартиру");
            Console.WriteLine("12 - посмотреть платеж");
            Console.WriteLine("13 - сумма платежей по дому");
            Console.WriteLine("14 - список людей");
            Console.WriteLine("15 - список квартир");
            Console.WriteLine("16 - список платежей");
            Console.WriteLine("0 - завершить работу");
            Console.Write("Введите номер пункта: ");

            menu = int.Parse(Console.ReadLine()!);
            Console.WriteLine();

            switch (menu)
            {
                case 1:
                    system.AddPerson();
                    break;

                case 2:
                    system.AddFlat();
                    break;

                case 3:
                    system.EditPerson();
                    break;

                case 4:
                    system.EditFlat();
                    break;

                case 5:
                    system.MoveInPerson();
                    break;

                case 6:
                    system.MoveOutPerson();
                    break;

                case 7:
                    system.AddBill();
                    break;

                case 8:
                    system.EditBill();
                    break;

                case 9:
                    system.PayBill();
                    break;

                case 10:
                    system.ShowPersonInfo();
                    break;

                case 11:
                    system.ShowFlatInfo();
                    break;

                case 12:
                    system.ShowBillInfo();
                    break;

                case 13:
                    system.ShowTotalBills();
                    break;

                case 14:
                    system.ShowAllPeople();
                    break;

                case 15:
                    system.ShowAllFlats();
                    break;

                case 16:
                    system.ShowAllBills();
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