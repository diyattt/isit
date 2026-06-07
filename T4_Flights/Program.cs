using System;
using System.Collections.Generic;

class Flights
{
    private int number;
    private string airline;
    private string planeModel;

    public int Number
    {
        get { return number; }
    }

    public string Airline
    {
        get { return airline; }
    }

    public string PlaneModel
    {
        get { return planeModel; }
    }

    public Flights(int number, string airline, string planeModel)
    {
        this.number = number;
        this.airline = airline;
        this.planeModel = planeModel;
    }

    public void EditInfo(string airline, string planeModel)
    {
        this.airline = airline;
        this.planeModel = planeModel;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер рейса: " + number);
        Console.WriteLine("Авиакомпания: " + airline);
        Console.WriteLine("Модель самолета: " + planeModel);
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

    public void EditInfo(string name, string city)
    {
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

class Departures
{
    private Flights flight;
    private Airports airport;
    private DateTime departureTime;

    public Flights Flight
    {
        get { return flight; }
    }

    public Airports Airport
    {
        get { return airport; }
    }

    public DateTime DepartureTime
    {
        get { return departureTime; }
    }

    public Departures(Flights flight, Airports airport, DateTime departureTime)
    {
        this.flight = flight;
        this.airport = airport;
        this.departureTime = departureTime;
    }

    public void EditInfo(Airports airport, DateTime departureTime)
    {
        this.airport = airport;
        this.departureTime = departureTime;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Рейс: " + flight.Number);
        Console.WriteLine("Аэропорт отправления: " + airport.Name + " (" + airport.Code + ")");
        Console.WriteLine("Время отправления: " + departureTime);
    }
}

class Arrivals
{
    private Flights flight;
    private Airports airport;
    private DateTime arrivalTime;

    public Flights Flight
    {
        get { return flight; }
    }

    public Airports Airport
    {
        get { return airport; }
    }

    public DateTime ArrivalTime
    {
        get { return arrivalTime; }
    }

    public Arrivals(Flights flight, Airports airport, DateTime arrivalTime)
    {
        this.flight = flight;
        this.airport = airport;
        this.arrivalTime = arrivalTime;
    }

    public void EditInfo(Airports airport, DateTime arrivalTime)
    {
        this.airport = airport;
        this.arrivalTime = arrivalTime;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Рейс: " + flight.Number);
        Console.WriteLine("Аэропорт прибытия: " + airport.Name + " (" + airport.Code + ")");
        Console.WriteLine("Время прибытия: " + arrivalTime);
    }
}

class FlightSystem
{
    private Dictionary<int, Flights> flightsList;
    private Dictionary<string, Airports> airportsList;
    private List<Departures> departuresList;
    private List<Arrivals> arrivalsList;

    public FlightSystem()
    {
        flightsList = new Dictionary<int, Flights>();
        airportsList = new Dictionary<string, Airports>();
        departuresList = new List<Departures>();
        arrivalsList = new List<Arrivals>();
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

        Console.Write("Модель самолета: ");
        string planeModel = Console.ReadLine()!;

        Flights flight = new Flights(number, airline, planeModel);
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

    public void EditFlight()
    {
        Console.Write("Номер рейса: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!flightsList.ContainsKey(number))
        {
            Console.WriteLine("Рейс не найден.");
            return;
        }

        Console.Write("Новая авиакомпания: ");
        string airline = Console.ReadLine()!;

        Console.Write("Новая модель самолета: ");
        string planeModel = Console.ReadLine()!;

        flightsList[number].EditInfo(airline, planeModel);

        Console.WriteLine("Данные рейса изменены.");
    }

    public void EditAirport()
    {
        Console.Write("Код аэропорта: ");
        string code = Console.ReadLine()!;

        if (!airportsList.ContainsKey(code))
        {
            Console.WriteLine("Аэропорт не найден.");
            return;
        }

        Console.Write("Новое название аэропорта: ");
        string name = Console.ReadLine()!;

        Console.Write("Новый город: ");
        string city = Console.ReadLine()!;

        airportsList[code].EditInfo(name, city);

        Console.WriteLine("Данные аэропорта изменены.");
    }

    public void AddDeparture()
    {
        Console.Write("Номер рейса: ");
        int flightNumber = int.Parse(Console.ReadLine()!);

        if (!flightsList.ContainsKey(flightNumber))
        {
            Console.WriteLine("Рейс не найден.");
            return;
        }

        Console.Write("Код аэропорта отправления: ");
        string airportCode = Console.ReadLine()!;

        if (!airportsList.ContainsKey(airportCode))
        {
            Console.WriteLine("Аэропорт не найден.");
            return;
        }

        Console.Write("Дата и время отправления (например 2026-06-07 15:30): ");
        DateTime time = DateTime.Parse(Console.ReadLine()!);

        Departures existingDeparture = null!;

        foreach (Departures item in departuresList)
        {
            if (item.Flight.Number == flightNumber)
            {
                existingDeparture = item;
                break;
            }
        }

        if (existingDeparture == null)
        {
            Departures departure = new Departures(flightsList[flightNumber], airportsList[airportCode], time);
            departuresList.Add(departure);
            Console.WriteLine("Отправление добавлено.");
        }
        else
        {
            existingDeparture.EditInfo(airportsList[airportCode], time);
            Console.WriteLine("Отправление изменено.");
        }
    }

    public void AddArrival()
    {
        Console.Write("Номер рейса: ");
        int flightNumber = int.Parse(Console.ReadLine()!);

        if (!flightsList.ContainsKey(flightNumber))
        {
            Console.WriteLine("Рейс не найден.");
            return;
        }

        Console.Write("Код аэропорта прибытия: ");
        string airportCode = Console.ReadLine()!;

        if (!airportsList.ContainsKey(airportCode))
        {
            Console.WriteLine("Аэропорт не найден.");
            return;
        }

        Console.Write("Дата и время прибытия (например 2026-06-07 18:00): ");
        DateTime time = DateTime.Parse(Console.ReadLine()!);

        Arrivals existingArrival = null!;

        foreach (Arrivals item in arrivalsList)
        {
            if (item.Flight.Number == flightNumber)
            {
                existingArrival = item;
                break;
            }
        }

        if (existingArrival == null)
        {
            Arrivals arrival = new Arrivals(flightsList[flightNumber], airportsList[airportCode], time);
            arrivalsList.Add(arrival);
            Console.WriteLine("Прибытие добавлено.");
        }
        else
        {
            existingArrival.EditInfo(airportsList[airportCode], time);
            Console.WriteLine("Прибытие изменено.");
        }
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

        foreach (Departures item in departuresList)
        {
            if (item.Flight.Number == number)
            {
                Console.WriteLine();
                Console.WriteLine("Данные отправления:");
                item.PrintInfo();
            }
        }

        foreach (Arrivals item in arrivalsList)
        {
            if (item.Flight.Number == number)
            {
                Console.WriteLine();
                Console.WriteLine("Данные прибытия:");
                item.PrintInfo();
            }
        }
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

    public void ShowDepartedNotArrivedFlights()
    {
        Console.WriteLine("Вылетевшие, но не прибывшие рейсы:");

        bool found = false;

        foreach (Departures departure in departuresList)
        {
            bool arrived = false;

            foreach (Arrivals arrival in arrivalsList)
            {
                if (arrival.Flight.Number == departure.Flight.Number)
                {
                    arrived = true;
                    break;
                }
            }

            if (!arrived)
            {
                Console.WriteLine("----------------");
                departure.Flight.PrintInfo();
                Console.WriteLine("Отправление:");
                departure.PrintInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Таких рейсов нет.");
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

    public void ShowAllAirports()
    {
        if (airportsList.Count == 0)
        {
            Console.WriteLine("Список аэропортов пуст.");
            return;
        }

        foreach (Airports airport in airportsList.Values)
        {
            Console.WriteLine("----------------");
            airport.PrintInfo();
        }
    }
}

class Program
{
    static void Main()
    {
        FlightSystem system = new FlightSystem();
        int menu;

        do
        {
            Console.WriteLine();
            Console.WriteLine("Меню учета авиарейсов");
            Console.WriteLine("1 - добавить рейс");
            Console.WriteLine("2 - добавить аэропорт");
            Console.WriteLine("3 - изменить рейс");
            Console.WriteLine("4 - изменить аэропорт");
            Console.WriteLine("5 - добавить или изменить отправление");
            Console.WriteLine("6 - добавить или изменить прибытие");
            Console.WriteLine("7 - посмотреть рейс");
            Console.WriteLine("8 - посмотреть аэропорт");
            Console.WriteLine("9 - вылетевшие, но не прибывшие рейсы");
            Console.WriteLine("10 - список рейсов");
            Console.WriteLine("11 - список аэропортов");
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
                    system.EditFlight();
                    break;

                case 4:
                    system.EditAirport();
                    break;

                case 5:
                    system.AddDeparture();
                    break;

                case 6:
                    system.AddArrival();
                    break;

                case 7:
                    system.ShowFlightInfo();
                    break;

                case 8:
                    system.ShowAirportInfo();
                    break;

                case 9:
                    system.ShowDepartedNotArrivedFlights();
                    break;

                case 10:
                    system.ShowAllFlights();
                    break;

                case 11:
                    system.ShowAllAirports();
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