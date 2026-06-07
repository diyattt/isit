using System;
using System.Collections.Generic;

class Flights
{
    private int number;
    private string airline;
    private string destination;

    public int Number
    {
        get { return number; }
    }

    public string Airline
    {
        get { return airline; }
    }

    public string Destination
    {
        get { return destination; }
    }

    public Flights(int number, string airline, string destination)
    {
        this.number = number;
        this.airline = airline;
        this.destination = destination;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер рейса: " + number);
        Console.WriteLine("Авиакомпания: " + airline);
        Console.WriteLine("Направление: " + destination);
    }
}

class Airports
{
    private string code;
    private string name;
    private string city;

    public string Code
    {
        get { return code; }
    }

    public string Name
    {
        get { return name; }
    }

    public string City
    {
        get { return city; }
    }

    public Airports(string code, string name, string city)
    {
        this.code = code;
        this.name = name;
        this.city = city;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Код аэропорта: " + code);
        Console.WriteLine("Название: " + name);
        Console.WriteLine("Город: " + city);
    }
}

class Customers
{
    private int passportNumber;
    private string fullName;
    private string phone;

    public int PassportNumber
    {
        get { return passportNumber; }
    }

    public string FullName
    {
        get { return fullName; }
    }

    public string Phone
    {
        get { return phone; }
    }

    public Customers(int passportNumber, string fullName, string phone)
    {
        this.passportNumber = passportNumber;
        this.fullName = fullName;
        this.phone = phone;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер паспорта: " + passportNumber);
        Console.WriteLine("ФИО клиента: " + fullName);
        Console.WriteLine("Телефон: " + phone);
    }
}

class Tickets
{
    private int ticketNumber;
    private Flights flight;
    private Airports airport;
    private Customers customer;
    private decimal price;
    private DateTime saleDate;

    public int TicketNumber
    {
        get { return ticketNumber; }
    }

    public Flights Flight
    {
        get { return flight; }
    }

    public Airports Airport
    {
        get { return airport; }
    }

    public Customers Customer
    {
        get { return customer; }
    }

    public decimal Price
    {
        get { return price; }
    }

    public DateTime SaleDate
    {
        get { return saleDate; }
    }

    public Tickets(int ticketNumber, Flights flight, Airports airport, Customers customer, decimal price)
    {
        this.ticketNumber = ticketNumber;
        this.flight = flight;
        this.airport = airport;
        this.customer = customer;
        this.price = price;
        this.saleDate = DateTime.Now;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер билета: " + ticketNumber);
        Console.WriteLine("Рейс: " + flight.Number);
        Console.WriteLine("Аэропорт: " + airport.Name + " (" + airport.Code + ")");
        Console.WriteLine("Клиент: " + customer.FullName);
        Console.WriteLine("Стоимость билета: " + price);
        Console.WriteLine("Дата продажи: " + saleDate.ToShortDateString());
    }
}

class TicketSystem
{
    private Dictionary<int, Flights> flightsList;
    private Dictionary<string, Airports> airportsList;
    private Dictionary<int, Customers> customersList;
    private Dictionary<int, Tickets> ticketsList;

    public TicketSystem()
    {
        flightsList = new Dictionary<int, Flights>();
        airportsList = new Dictionary<string, Airports>();
        customersList = new Dictionary<int, Customers>();
        ticketsList = new Dictionary<int, Tickets>();
    }

    public void AddFlight()
    {
        Console.Write("Номер рейса: ");
        int number = int.Parse(Console.ReadLine()!);

        if (flightsList.ContainsKey(number))
        {
            Console.WriteLine("Рейс с таким номером уже есть.");
            return;
        }

        Console.Write("Авиакомпания: ");
        string airline = Console.ReadLine()!;

        Console.Write("Направление: ");
        string destination = Console.ReadLine()!;

        Flights flight = new Flights(number, airline, destination);
        flightsList.Add(number, flight);

        Console.WriteLine("Рейс добавлен.");
    }

    public void AddAirport()
    {
        Console.Write("Код аэропорта: ");
        string code = Console.ReadLine()!;

        if (airportsList.ContainsKey(code))
        {
            Console.WriteLine("Аэропорт с таким кодом уже есть.");
            return;
        }

        Console.Write("Название аэропорта: ");
        string name = Console.ReadLine()!;

        Console.Write("Город: ");
        string city = Console.ReadLine()!;

        Airports airport = new Airports(code, name, city);
        airportsList.Add(code, airport);

        Console.WriteLine("Аэропорт добавлен.");
    }

    public void AddCustomer()
    {
        Console.Write("Номер паспорта клиента: ");
        int passportNumber = int.Parse(Console.ReadLine()!);

        if (customersList.ContainsKey(passportNumber))
        {
            Console.WriteLine("Клиент с таким паспортом уже есть.");
            return;
        }

        Console.Write("ФИО клиента: ");
        string fullName = Console.ReadLine()!;

        Console.Write("Телефон: ");
        string phone = Console.ReadLine()!;

        Customers customer = new Customers(passportNumber, fullName, phone);
        customersList.Add(passportNumber, customer);

        Console.WriteLine("Клиент добавлен.");
    }

    public void SellTicket()
    {
        Console.Write("Номер билета: ");
        int ticketNumber = int.Parse(Console.ReadLine()!);

        if (ticketsList.ContainsKey(ticketNumber))
        {
            Console.WriteLine("Билет с таким номером уже есть.");
            return;
        }

        Console.Write("Номер рейса: ");
        int flightNumber = int.Parse(Console.ReadLine()!);

        if (!flightsList.ContainsKey(flightNumber))
        {
            Console.WriteLine("Рейс не найден.");
            return;
        }

        Console.Write("Код аэропорта: ");
        string airportCode = Console.ReadLine()!;

        if (!airportsList.ContainsKey(airportCode))
        {
            Console.WriteLine("Аэропорт не найден.");
            return;
        }

        Console.Write("Номер паспорта клиента: ");
        int passportNumber = int.Parse(Console.ReadLine()!);

        if (!customersList.ContainsKey(passportNumber))
        {
            Console.WriteLine("Клиент не найден.");
            return;
        }

        Console.Write("Стоимость билета: ");
        decimal price = decimal.Parse(Console.ReadLine()!);

        if (price <= 0)
        {
            Console.WriteLine("Стоимость должна быть больше нуля.");
            return;
        }

        Tickets ticket = new Tickets(
            ticketNumber,
            flightsList[flightNumber],
            airportsList[airportCode],
            customersList[passportNumber],
            price
        );

        ticketsList.Add(ticketNumber, ticket);

        Console.WriteLine("Продажа билета оформлена.");
    }

    public void ShowFlightInfo()
    {
        Console.Write("Номер рейса: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!flightsList.ContainsKey(number))
        {
            Console.WriteLine("Рейс не найден.");
            return;
        }

        flightsList[number].PrintInfo();
    }

    public void ShowAirportInfo()
    {
        Console.Write("Код аэропорта: ");
        string code = Console.ReadLine()!;

        if (!airportsList.ContainsKey(code))
        {
            Console.WriteLine("Аэропорт не найден.");
            return;
        }

        airportsList[code].PrintInfo();
    }

    public void ShowCustomerInfo()
    {
        Console.Write("Номер паспорта клиента: ");
        int passportNumber = int.Parse(Console.ReadLine()!);

        if (!customersList.ContainsKey(passportNumber))
        {
            Console.WriteLine("Клиент не найден.");
            return;
        }

        customersList[passportNumber].PrintInfo();

        Console.WriteLine();
        Console.WriteLine("Купленные билеты:");

        bool found = false;

        foreach (Tickets ticket in ticketsList.Values)
        {
            if (ticket.Customer.PassportNumber == passportNumber)
            {
                Console.WriteLine("----------------");
                ticket.PrintInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("У клиента пока нет купленных билетов.");
        }
    }

    public void ShowTicketInfo()
    {
        Console.Write("Номер билета: ");
        int ticketNumber = int.Parse(Console.ReadLine()!);

        if (!ticketsList.ContainsKey(ticketNumber))
        {
            Console.WriteLine("Билет не найден.");
            return;
        }

        ticketsList[ticketNumber].PrintInfo();
    }

    public void ShowRevenue()
    {
        decimal sum = 0;

        foreach (Tickets ticket in ticketsList.Values)
        {
            sum += ticket.Price;
        }

        Console.WriteLine("Общая выручка за билеты: " + sum);
    }

    public void ShowAllTickets()
    {
        if (ticketsList.Count == 0)
        {
            Console.WriteLine("Список билетов пуст.");
            return;
        }

        foreach (Tickets ticket in ticketsList.Values)
        {
            Console.WriteLine("----------------");
            ticket.PrintInfo();
        }
    }

    public void ShowAllFlights()
    {
        if (flightsList.Count == 0)
        {
            Console.WriteLine("Список рейсов пуст.");
            return;
        }

        foreach (Flights flight in flightsList.Values)
        {
            Console.WriteLine("----------------");
            flight.PrintInfo();
        }
    }

    public void ShowAllCustomers()
    {
        if (customersList.Count == 0)
        {
            Console.WriteLine("Список клиентов пуст.");
            return;
        }

        foreach (Customers customer in customersList.Values)
        {
            Console.WriteLine("----------------");
            customer.PrintInfo();
        }
    }
}

class Program
{
    static void Main()
    {
        TicketSystem system = new TicketSystem();
        int menu;

        do
        {
            Console.WriteLine();
            Console.WriteLine("Меню продажи авиабилетов");
            Console.WriteLine("1 - добавить рейс");
            Console.WriteLine("2 - добавить аэропорт");
            Console.WriteLine("3 - добавить клиента");
            Console.WriteLine("4 - оформить продажу билета");
            Console.WriteLine("5 - посмотреть рейс");
            Console.WriteLine("6 - посмотреть аэропорт");
            Console.WriteLine("7 - посмотреть клиента");
            Console.WriteLine("8 - посмотреть билет");
            Console.WriteLine("9 - посчитать выручку");
            Console.WriteLine("10 - список билетов");
            Console.WriteLine("11 - список рейсов");
            Console.WriteLine("12 - список клиентов");
            Console.WriteLine("0 - завершить работу");
            Console.Write("Введите номер пункта: ");

            menu = int.Parse(Console.ReadLine()!);
            Console.WriteLine();

            switch (menu)
            {
                case 1:
                    system.AddFlight();
                    break;

                case 2:
                    system.AddAirport();
                    break;

                case 3:
                    system.AddCustomer();
                    break;

                case 4:
                    system.SellTicket();
                    break;

                case 5:
                    system.ShowFlightInfo();
                    break;

                case 6:
                    system.ShowAirportInfo();
                    break;

                case 7:
                    system.ShowCustomerInfo();
                    break;

                case 8:
                    system.ShowTicketInfo();
                    break;

                case 9:
                    system.ShowRevenue();
                    break;

                case 10:
                    system.ShowAllTickets();
                    break;

                case 11:
                    system.ShowAllFlights();
                    break;

                case 12:
                    system.ShowAllCustomers();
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