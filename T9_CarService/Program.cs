using System;
using System.Collections.Generic;

class Cars
{
    private string plateNumber;
    private string brand;
    private string model;
    private int year;
    private Customers? owner;

    public string PlateNumber
    {
        get { return plateNumber; }
    }

    public string Brand
    {
        get { return brand; }
    }

    public string Model
    {
        get { return model; }
    }

    public int Year
    {
        get { return year; }
    }

    public Customers? Owner
    {
        get { return owner; }
    }

    public Cars(string plateNumber, string brand, string model, int year)
    {
        this.plateNumber = plateNumber;
        this.brand = brand;
        this.model = model;
        this.year = year;
        this.owner = null;
    }

    public void SetOwner(Customers owner)
    {
        this.owner = owner;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Госномер: " + plateNumber);
        Console.WriteLine("Марка: " + brand);
        Console.WriteLine("Модель: " + model);
        Console.WriteLine("Год выпуска: " + year);

        if (owner == null)
        {
            Console.WriteLine("Владелец: не указан");
        }
        else
        {
            Console.WriteLine("Владелец: " + owner.FullName);
        }
    }
}

class Mechanics
{
    private int personnelNumber;
    private string fullName;
    private string specialization;

    public int PersonnelNumber
    {
        get { return personnelNumber; }
    }

    public string FullName
    {
        get { return fullName; }
    }

    public string Specialization
    {
        get { return specialization; }
    }

    public Mechanics(int personnelNumber, string fullName, string specialization)
    {
        this.personnelNumber = personnelNumber;
        this.fullName = fullName;
        this.specialization = specialization;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Табельный номер мастера: " + personnelNumber);
        Console.WriteLine("ФИО мастера: " + fullName);
        Console.WriteLine("Специализация: " + specialization);
    }
}

class Customers
{
    private int customerCode;
    private string fullName;
    private string phone;

    public int CustomerCode
    {
        get { return customerCode; }
    }

    public string FullName
    {
        get { return fullName; }
    }

    public string Phone
    {
        get { return phone; }
    }

    public Customers(int customerCode, string fullName, string phone)
    {
        this.customerCode = customerCode;
        this.fullName = fullName;
        this.phone = phone;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Код клиента: " + customerCode);
        Console.WriteLine("ФИО клиента: " + fullName);
        Console.WriteLine("Телефон: " + phone);
    }
}

class Repairs
{
    private int repairNumber;
    private Cars car;
    private Mechanics mechanic;
    private Customers customer;
    private string workDescription;
    private decimal price;
    private DateTime repairDate;

    public int RepairNumber
    {
        get { return repairNumber; }
    }

    public Cars Car
    {
        get { return car; }
    }

    public Mechanics Mechanic
    {
        get { return mechanic; }
    }

    public Customers Customer
    {
        get { return customer; }
    }

    public string WorkDescription
    {
        get { return workDescription; }
    }

    public decimal Price
    {
        get { return price; }
    }

    public DateTime RepairDate
    {
        get { return repairDate; }
    }

    public Repairs(int repairNumber, Cars car, Mechanics mechanic, Customers customer, string workDescription, decimal price)
    {
        this.repairNumber = repairNumber;
        this.car = car;
        this.mechanic = mechanic;
        this.customer = customer;
        this.workDescription = workDescription;
        this.price = price;
        this.repairDate = DateTime.Now;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер ремонта: " + repairNumber);
        Console.WriteLine("Автомобиль: " + car.Brand + " " + car.Model + ", " + car.PlateNumber);
        Console.WriteLine("Клиент: " + customer.FullName);
        Console.WriteLine("Мастер: " + mechanic.FullName);
        Console.WriteLine("Описание работ: " + workDescription);
        Console.WriteLine("Стоимость: " + price);
        Console.WriteLine("Дата ремонта: " + repairDate.ToShortDateString());
    }
}

class CarServiceSystem
{
    private Dictionary<string, Cars> carsList;
    private Dictionary<int, Mechanics> mechanicsList;
    private Dictionary<int, Customers> customersList;
    private Dictionary<int, Repairs> repairsList;

    public CarServiceSystem()
    {
        carsList = new Dictionary<string, Cars>();
        mechanicsList = new Dictionary<int, Mechanics>();
        customersList = new Dictionary<int, Customers>();
        repairsList = new Dictionary<int, Repairs>();
    }

    public void AddCustomer()
    {
        Console.Write("Код клиента: ");
        int code = int.Parse(Console.ReadLine()!);

        if (customersList.ContainsKey(code))
        {
            Console.WriteLine("Клиент с таким кодом уже есть.");
            return;
        }

        Console.Write("ФИО клиента: ");
        string fullName = Console.ReadLine()!;

        Console.Write("Телефон: ");
        string phone = Console.ReadLine()!;

        Customers customer = new Customers(code, fullName, phone);
        customersList.Add(code, customer);

        Console.WriteLine("Клиент добавлен.");
    }

    public void AddMechanic()
    {
        Console.Write("Табельный номер мастера: ");
        int number = int.Parse(Console.ReadLine()!);

        if (mechanicsList.ContainsKey(number))
        {
            Console.WriteLine("Мастер с таким номером уже есть.");
            return;
        }

        Console.Write("ФИО мастера: ");
        string fullName = Console.ReadLine()!;

        Console.Write("Специализация: ");
        string specialization = Console.ReadLine()!;

        Mechanics mechanic = new Mechanics(number, fullName, specialization);
        mechanicsList.Add(number, mechanic);

        Console.WriteLine("Мастер добавлен.");
    }

    public void AddCar()
    {
        Console.Write("Госномер автомобиля: ");
        string plateNumber = Console.ReadLine()!;

        if (carsList.ContainsKey(plateNumber))
        {
            Console.WriteLine("Автомобиль с таким госномером уже есть.");
            return;
        }

        Console.Write("Марка: ");
        string brand = Console.ReadLine()!;

        Console.Write("Модель: ");
        string model = Console.ReadLine()!;

        Console.Write("Год выпуска: ");
        int year = int.Parse(Console.ReadLine()!);

        Cars car = new Cars(plateNumber, brand, model, year);

        Console.Write("Код клиента-владельца: ");
        int customerCode = int.Parse(Console.ReadLine()!);

        if (customersList.ContainsKey(customerCode))
        {
            car.SetOwner(customersList[customerCode]);
        }
        else
        {
            Console.WriteLine("Клиент не найден, автомобиль добавлен без владельца.");
        }

        carsList.Add(plateNumber, car);

        Console.WriteLine("Автомобиль добавлен.");
    }

    public void AddRepair()
    {
        Console.Write("Номер ремонта: ");
        int repairNumber = int.Parse(Console.ReadLine()!);

        if (repairsList.ContainsKey(repairNumber))
        {
            Console.WriteLine("Ремонт с таким номером уже есть.");
            return;
        }

        Console.Write("Госномер автомобиля: ");
        string plateNumber = Console.ReadLine()!;

        if (!carsList.ContainsKey(plateNumber))
        {
            Console.WriteLine("Автомобиль не найден.");
            return;
        }

        Console.Write("Табельный номер мастера: ");
        int mechanicNumber = int.Parse(Console.ReadLine()!);

        if (!mechanicsList.ContainsKey(mechanicNumber))
        {
            Console.WriteLine("Мастер не найден.");
            return;
        }

        Console.Write("Код клиента: ");
        int customerCode = int.Parse(Console.ReadLine()!);

        if (!customersList.ContainsKey(customerCode))
        {
            Console.WriteLine("Клиент не найден.");
            return;
        }

        Console.Write("Описание выполненных работ: ");
        string description = Console.ReadLine()!;

        Console.Write("Стоимость ремонта: ");
        decimal price = decimal.Parse(Console.ReadLine()!);

        Repairs repair = new Repairs(
            repairNumber,
            carsList[plateNumber],
            mechanicsList[mechanicNumber],
            customersList[customerCode],
            description,
            price
        );

        repairsList.Add(repairNumber, repair);

        Console.WriteLine("Ремонт добавлен.");
    }

    public void ShowCarInfo()
    {
        Console.Write("Госномер автомобиля: ");
        string plateNumber = Console.ReadLine()!;

        if (!carsList.ContainsKey(plateNumber))
        {
            Console.WriteLine("Автомобиль не найден.");
            return;
        }

        carsList[plateNumber].PrintInfo();

        Console.WriteLine();
        Console.WriteLine("История ремонтов:");

        bool found = false;

        foreach (Repairs repair in repairsList.Values)
        {
            if (repair.Car.PlateNumber == plateNumber)
            {
                Console.WriteLine("----------------");
                repair.PrintInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Ремонты по автомобилю не найдены.");
        }
    }

    public void ShowMechanicInfo()
    {
        Console.Write("Табельный номер мастера: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!mechanicsList.ContainsKey(number))
        {
            Console.WriteLine("Мастер не найден.");
            return;
        }

        mechanicsList[number].PrintInfo();
    }

    public void ShowCustomerInfo()
    {
        Console.Write("Код клиента: ");
        int code = int.Parse(Console.ReadLine()!);

        if (!customersList.ContainsKey(code))
        {
            Console.WriteLine("Клиент не найден.");
            return;
        }

        customersList[code].PrintInfo();

        Console.WriteLine();
        Console.WriteLine("Автомобили клиента:");

        bool foundCars = false;

        foreach (Cars car in carsList.Values)
        {
            if (car.Owner != null && car.Owner.CustomerCode == code)
            {
                Console.WriteLine("----------------");
                car.PrintInfo();
                foundCars = true;
            }
        }

        if (!foundCars)
        {
            Console.WriteLine("Автомобили клиента не найдены.");
        }
    }

    public void ShowRepairInfo()
    {
        Console.Write("Номер ремонта: ");
        int repairNumber = int.Parse(Console.ReadLine()!);

        if (!repairsList.ContainsKey(repairNumber))
        {
            Console.WriteLine("Ремонт не найден.");
            return;
        }

        repairsList[repairNumber].PrintInfo();
    }

    public void CountRepairsByMechanic()
    {
        Console.Write("Табельный номер мастера: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!mechanicsList.ContainsKey(number))
        {
            Console.WriteLine("Мастер не найден.");
            return;
        }

        int count = 0;

        foreach (Repairs repair in repairsList.Values)
        {
            if (repair.Mechanic.PersonnelNumber == number)
            {
                count++;
            }
        }

        Console.WriteLine("Количество заказов у мастера " + mechanicsList[number].FullName + ": " + count);
    }

    public void ShowAllCars()
    {
        if (carsList.Count == 0)
        {
            Console.WriteLine("Список автомобилей пуст.");
            return;
        }

        foreach (Cars car in carsList.Values)
        {
            Console.WriteLine("----------------");
            car.PrintInfo();
        }
    }

    public void ShowAllMechanics()
    {
        if (mechanicsList.Count == 0)
        {
            Console.WriteLine("Список мастеров пуст.");
            return;
        }

        foreach (Mechanics mechanic in mechanicsList.Values)
        {
            Console.WriteLine("----------------");
            mechanic.PrintInfo();
        }
    }

    public void ShowAllRepairs()
    {
        if (repairsList.Count == 0)
        {
            Console.WriteLine("Список ремонтов пуст.");
            return;
        }

        foreach (Repairs repair in repairsList.Values)
        {
            Console.WriteLine("----------------");
            repair.PrintInfo();
        }
    }
}

class Program
{
    static void Main()
    {
        CarServiceSystem system = new CarServiceSystem();
        int menu;

        do
        {
            Console.WriteLine();
            Console.WriteLine("Меню автосервиса");
            Console.WriteLine("1 - добавить клиента");
            Console.WriteLine("2 - добавить мастера");
            Console.WriteLine("3 - добавить автомобиль");
            Console.WriteLine("4 - добавить ремонт");
            Console.WriteLine("5 - посмотреть автомобиль");
            Console.WriteLine("6 - посмотреть мастера");
            Console.WriteLine("7 - посмотреть клиента");
            Console.WriteLine("8 - посмотреть ремонт");
            Console.WriteLine("9 - число заказов мастера");
            Console.WriteLine("10 - список автомобилей");
            Console.WriteLine("11 - список мастеров");
            Console.WriteLine("12 - список ремонтов");
            Console.WriteLine("0 - завершить работу");
            Console.Write("Введите номер пункта: ");

            menu = int.Parse(Console.ReadLine()!);
            Console.WriteLine();

            switch (menu)
            {
                case 1:
                    system.AddCustomer();
                    break;

                case 2:
                    system.AddMechanic();
                    break;

                case 3:
                    system.AddCar();
                    break;

                case 4:
                    system.AddRepair();
                    break;

                case 5:
                    system.ShowCarInfo();
                    break;

                case 6:
                    system.ShowMechanicInfo();
                    break;

                case 7:
                    system.ShowCustomerInfo();
                    break;

                case 8:
                    system.ShowRepairInfo();
                    break;

                case 9:
                    system.CountRepairsByMechanic();
                    break;

                case 10:
                    system.ShowAllCars();
                    break;

                case 11:
                    system.ShowAllMechanics();
                    break;

                case 12:
                    system.ShowAllRepairs();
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