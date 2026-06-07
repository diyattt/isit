using System;
using System.Collections.Generic;

class Cars
{
    private string carNumber;
    private string brand;
    private string model;
    private string color;

    public string CarNumber
    {
        get { return carNumber; }
    }

    public string Brand
    {
        get { return brand; }
    }

    public string Model
    {
        get { return model; }
    }

    public string Color
    {
        get { return color; }
    }

    public Cars(string carNumber, string brand, string model, string color)
    {
        this.carNumber = carNumber;
        this.brand = brand;
        this.model = model;
        this.color = color;
    }

    public void EditInfo(string brand, string model, string color)
    {
        this.brand = brand;
        this.model = model;
        this.color = color;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Госномер автомобиля: " + carNumber);
        Console.WriteLine("Марка: " + brand);
        Console.WriteLine("Модель: " + model);
        Console.WriteLine("Цвет: " + color);
    }
}

class Drivers
{
    private int driverCode;
    private string fullName;
    private string phone;
    private Cars? car;

    public int DriverCode
    {
        get { return driverCode; }
    }

    public string FullName
    {
        get { return fullName; }
    }

    public string Phone
    {
        get { return phone; }
    }

    public Cars? Car
    {
        get { return car; }
    }

    public Drivers(int driverCode, string fullName, string phone)
    {
        this.driverCode = driverCode;
        this.fullName = fullName;
        this.phone = phone;
        this.car = null;
    }

    public void EditInfo(string fullName, string phone)
    {
        this.fullName = fullName;
        this.phone = phone;
    }

    public void SetCar(Cars car)
    {
        this.car = car;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Код водителя: " + driverCode);
        Console.WriteLine("ФИО водителя: " + fullName);
        Console.WriteLine("Телефон: " + phone);

        if (car == null)
        {
            Console.WriteLine("Автомобиль: не назначен");
        }
        else
        {
            Console.WriteLine("Автомобиль: " + car.Brand + " " + car.Model + ", " + car.CarNumber);
        }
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

    public void EditInfo(string fullName, string phone)
    {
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

class Customs
{
    private int orderNumber;
    private Drivers driver;
    private Customers customer;
    private string startAddress;
    private string finishAddress;
    private decimal price;
    private DateTime orderDate;

    public int OrderNumber
    {
        get { return orderNumber; }
    }

    public Drivers Driver
    {
        get { return driver; }
    }

    public Customers Customer
    {
        get { return customer; }
    }

    public string StartAddress
    {
        get { return startAddress; }
    }

    public string FinishAddress
    {
        get { return finishAddress; }
    }

    public decimal Price
    {
        get { return price; }
    }

    public DateTime OrderDate
    {
        get { return orderDate; }
    }

    public Customs(int orderNumber, Drivers driver, Customers customer, string startAddress, string finishAddress, decimal price, DateTime orderDate)
    {
        this.orderNumber = orderNumber;
        this.driver = driver;
        this.customer = customer;
        this.startAddress = startAddress;
        this.finishAddress = finishAddress;
        this.price = price;
        this.orderDate = orderDate;
    }

    public void EditInfo(string startAddress, string finishAddress, decimal price, DateTime orderDate)
    {
        this.startAddress = startAddress;
        this.finishAddress = finishAddress;
        this.price = price;
        this.orderDate = orderDate;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер заказа: " + orderNumber);
        Console.WriteLine("Водитель: " + driver.FullName);
        Console.WriteLine("Клиент: " + customer.FullName);
        Console.WriteLine("Адрес подачи: " + startAddress);
        Console.WriteLine("Адрес назначения: " + finishAddress);
        Console.WriteLine("Стоимость: " + price);
        Console.WriteLine("Дата заказа: " + orderDate.ToShortDateString());
    }
}

class TaxiSystem
{
    private Dictionary<string, Cars> carsList;
    private Dictionary<int, Drivers> driversList;
    private Dictionary<int, Customers> customersList;
    private Dictionary<int, Customs> customsList;

    public TaxiSystem()
    {
        carsList = new Dictionary<string, Cars>();
        driversList = new Dictionary<int, Drivers>();
        customersList = new Dictionary<int, Customers>();
        customsList = new Dictionary<int, Customs>();
    }

    public void AddCar()
    {
        Console.Write("Госномер автомобиля: ");
        string carNumber = Console.ReadLine()!;

        if (carsList.ContainsKey(carNumber))
        {
            Console.WriteLine("Автомобиль с таким номером уже есть.");
            return;
        }

        Console.Write("Марка: ");
        string brand = Console.ReadLine()!;

        Console.Write("Модель: ");
        string model = Console.ReadLine()!;

        Console.Write("Цвет: ");
        string color = Console.ReadLine()!;

        Cars car = new Cars(carNumber, brand, model, color);
        carsList.Add(carNumber, car);

        Console.WriteLine("Автомобиль добавлен.");
    }

    public void AddDriver()
    {
        Console.Write("Код водителя: ");
        int code = int.Parse(Console.ReadLine()!);

        if (driversList.ContainsKey(code))
        {
            Console.WriteLine("Водитель с таким кодом уже есть.");
            return;
        }

        Console.Write("ФИО водителя: ");
        string fullName = Console.ReadLine()!;

        Console.Write("Телефон: ");
        string phone = Console.ReadLine()!;

        Drivers driver = new Drivers(code, fullName, phone);

        Console.Write("Госномер автомобиля: ");
        string carNumber = Console.ReadLine()!;

        if (carsList.ContainsKey(carNumber))
        {
            driver.SetCar(carsList[carNumber]);
        }
        else
        {
            Console.WriteLine("Автомобиль не найден, водитель добавлен без автомобиля.");
        }

        driversList.Add(code, driver);

        Console.WriteLine("Водитель добавлен.");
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

    public void AddOrder()
    {
        Console.Write("Номер заказа: ");
        int orderNumber = int.Parse(Console.ReadLine()!);

        if (customsList.ContainsKey(orderNumber))
        {
            Console.WriteLine("Заказ с таким номером уже есть.");
            return;
        }

        Console.Write("Код водителя: ");
        int driverCode = int.Parse(Console.ReadLine()!);

        if (!driversList.ContainsKey(driverCode))
        {
            Console.WriteLine("Водитель не найден.");
            return;
        }

        Console.Write("Код клиента: ");
        int customerCode = int.Parse(Console.ReadLine()!);

        if (!customersList.ContainsKey(customerCode))
        {
            Console.WriteLine("Клиент не найден.");
            return;
        }

        Console.Write("Адрес подачи: ");
        string startAddress = Console.ReadLine()!;

        Console.Write("Адрес назначения: ");
        string finishAddress = Console.ReadLine()!;

        Console.Write("Стоимость заказа: ");
        decimal price = decimal.Parse(Console.ReadLine()!);

        Console.Write("Дата заказа (например 2026-06-07): ");
        DateTime orderDate = DateTime.Parse(Console.ReadLine()!);

        Customs order = new Customs(
            orderNumber,
            driversList[driverCode],
            customersList[customerCode],
            startAddress,
            finishAddress,
            price,
            orderDate
        );

        customsList.Add(orderNumber, order);

        Console.WriteLine("Заказ добавлен.");
    }

    public void EditCar()
    {
        Console.Write("Госномер автомобиля: ");
        string carNumber = Console.ReadLine()!;

        if (!carsList.ContainsKey(carNumber))
        {
            Console.WriteLine("Автомобиль не найден.");
            return;
        }

        Console.Write("Новая марка: ");
        string brand = Console.ReadLine()!;

        Console.Write("Новая модель: ");
        string model = Console.ReadLine()!;

        Console.Write("Новый цвет: ");
        string color = Console.ReadLine()!;

        carsList[carNumber].EditInfo(brand, model, color);

        Console.WriteLine("Данные автомобиля изменены.");
    }

    public void EditDriver()
    {
        Console.Write("Код водителя: ");
        int code = int.Parse(Console.ReadLine()!);

        if (!driversList.ContainsKey(code))
        {
            Console.WriteLine("Водитель не найден.");
            return;
        }

        Console.Write("Новое ФИО водителя: ");
        string fullName = Console.ReadLine()!;

        Console.Write("Новый телефон: ");
        string phone = Console.ReadLine()!;

        driversList[code].EditInfo(fullName, phone);

        Console.WriteLine("Данные водителя изменены.");
    }

    public void EditCustomer()
    {
        Console.Write("Код клиента: ");
        int code = int.Parse(Console.ReadLine()!);

        if (!customersList.ContainsKey(code))
        {
            Console.WriteLine("Клиент не найден.");
            return;
        }

        Console.Write("Новое ФИО клиента: ");
        string fullName = Console.ReadLine()!;

        Console.Write("Новый телефон: ");
        string phone = Console.ReadLine()!;

        customersList[code].EditInfo(fullName, phone);

        Console.WriteLine("Данные клиента изменены.");
    }

    public void EditOrder()
    {
        Console.Write("Номер заказа: ");
        int orderNumber = int.Parse(Console.ReadLine()!);

        if (!customsList.ContainsKey(orderNumber))
        {
            Console.WriteLine("Заказ не найден.");
            return;
        }

        Console.Write("Новый адрес подачи: ");
        string startAddress = Console.ReadLine()!;

        Console.Write("Новый адрес назначения: ");
        string finishAddress = Console.ReadLine()!;

        Console.Write("Новая стоимость: ");
        decimal price = decimal.Parse(Console.ReadLine()!);

        Console.Write("Новая дата заказа (например 2026-06-07): ");
        DateTime orderDate = DateTime.Parse(Console.ReadLine()!);

        customsList[orderNumber].EditInfo(startAddress, finishAddress, price, orderDate);

        Console.WriteLine("Данные заказа изменены.");
    }

    public void ShowCarInfo()
    {
        Console.Write("Госномер автомобиля: ");
        string carNumber = Console.ReadLine()!;

        if (!carsList.ContainsKey(carNumber))
        {
            Console.WriteLine("Автомобиль не найден.");
            return;
        }

        carsList[carNumber].PrintInfo();
    }

    public void ShowDriverInfo()
    {
        Console.Write("Код водителя: ");
        int code = int.Parse(Console.ReadLine()!);

        if (!driversList.ContainsKey(code))
        {
            Console.WriteLine("Водитель не найден.");
            return;
        }

        driversList[code].PrintInfo();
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
    }

    public void ShowOrderInfo()
    {
        Console.Write("Номер заказа: ");
        int orderNumber = int.Parse(Console.ReadLine()!);

        if (!customsList.ContainsKey(orderNumber))
        {
            Console.WriteLine("Заказ не найден.");
            return;
        }

        customsList[orderNumber].PrintInfo();
    }

    public void CountOrdersByDate()
    {
        Console.Write("Введите дату для подсчета заказов (например 2026-06-07): ");
        DateTime date = DateTime.Parse(Console.ReadLine()!);

        int count = 0;

        foreach (Customs order in customsList.Values)
        {
            if (order.OrderDate.Date == date.Date)
            {
                count++;
            }
        }

        Console.WriteLine("Количество заказов за " + date.ToShortDateString() + ": " + count);
    }

    public void ShowAllOrders()
    {
        if (customsList.Count == 0)
        {
            Console.WriteLine("Список заказов пуст.");
            return;
        }

        foreach (Customs order in customsList.Values)
        {
            Console.WriteLine("----------------");
            order.PrintInfo();
        }
    }
}

class Program
{
    static void Main()
    {
        TaxiSystem system = new TaxiSystem();
        int menu;

        do
        {
            Console.WriteLine();
            Console.WriteLine("Меню службы такси");
            Console.WriteLine("1 - добавить автомобиль");
            Console.WriteLine("2 - добавить водителя");
            Console.WriteLine("3 - добавить клиента");
            Console.WriteLine("4 - добавить заказ");
            Console.WriteLine("5 - изменить автомобиль");
            Console.WriteLine("6 - изменить водителя");
            Console.WriteLine("7 - изменить клиента");
            Console.WriteLine("8 - изменить заказ");
            Console.WriteLine("9 - посмотреть автомобиль");
            Console.WriteLine("10 - посмотреть водителя");
            Console.WriteLine("11 - посмотреть клиента");
            Console.WriteLine("12 - посмотреть заказ");
            Console.WriteLine("13 - количество заказов за день");
            Console.WriteLine("14 - список заказов");
            Console.WriteLine("0 - завершить работу");
            Console.Write("Введите номер пункта: ");

            menu = int.Parse(Console.ReadLine()!);
            Console.WriteLine();

            switch (menu)
            {
                case 1:
                    system.AddCar();
                    break;

                case 2:
                    system.AddDriver();
                    break;

                case 3:
                    system.AddCustomer();
                    break;

                case 4:
                    system.AddOrder();
                    break;

                case 5:
                    system.EditCar();
                    break;

                case 6:
                    system.EditDriver();
                    break;

                case 7:
                    system.EditCustomer();
                    break;

                case 8:
                    system.EditOrder();
                    break;

                case 9:
                    system.ShowCarInfo();
                    break;

                case 10:
                    system.ShowDriverInfo();
                    break;

                case 11:
                    system.ShowCustomerInfo();
                    break;

                case 12:
                    system.ShowOrderInfo();
                    break;

                case 13:
                    system.CountOrdersByDate();
                    break;

                case 14:
                    system.ShowAllOrders();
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
