using System;
using System.Collections.Generic;

class Computers
{
    private int inventoryNumber;
    private string name;
    private string ipAddress;
    private Rooms? room;

    public int InventoryNumber
    {
        get { return inventoryNumber; }
    }

    public string Name
    {
        get { return name; }
    }

    public string IpAddress
    {
        get { return ipAddress; }
    }

    public Rooms? Room
    {
        get { return room; }
    }

    public Computers(int inventoryNumber, string name, string ipAddress)
    {
        this.inventoryNumber = inventoryNumber;
        this.name = name;
        this.ipAddress = ipAddress;
        this.room = null;
    }

    public void EditInfo(string name, string ipAddress)
    {
        this.name = name;
        this.ipAddress = ipAddress;
    }

    public void SetRoom(Rooms room)
    {
        this.room = room;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Инвентарный номер: " + inventoryNumber);
        Console.WriteLine("Название компьютера: " + name);
        Console.WriteLine("IP-адрес: " + ipAddress);

        if (room == null)
        {
            Console.WriteLine("Комната: не назначена");
        }
        else
        {
            Console.WriteLine("Комната: №" + room.Number);
        }
    }
}

class Rooms
{
    private int number;
    private string department;
    private string responsiblePerson;

    public int Number
    {
        get { return number; }
    }

    public string Department
    {
        get { return department; }
    }

    public string ResponsiblePerson
    {
        get { return responsiblePerson; }
    }

    public Rooms(int number, string department, string responsiblePerson)
    {
        this.number = number;
        this.department = department;
        this.responsiblePerson = responsiblePerson;
    }

    public void EditInfo(string department, string responsiblePerson)
    {
        this.department = department;
        this.responsiblePerson = responsiblePerson;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер комнаты: " + number);
        Console.WriteLine("Отдел: " + department);
        Console.WriteLine("Ответственный: " + responsiblePerson);
    }
}

class Types
{
    private int code;
    private string name;
    private string unit;

    public int Code
    {
        get { return code; }
    }

    public string Name
    {
        get { return name; }
    }

    public string Unit
    {
        get { return unit; }
    }

    public Types(int code, string name, string unit)
    {
        this.code = code;
        this.name = name;
        this.unit = unit;
    }

    public void EditInfo(string name, string unit)
    {
        this.name = name;
        this.unit = unit;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Код типа: " + code);
        Console.WriteLine("Название типа: " + name);
        Console.WriteLine("Единица измерения: " + unit);
    }
}

class Accessories
{
    private int accessoryNumber;
    private Computers computer;
    private Types type;
    private string model;
    private double value;

    public int AccessoryNumber
    {
        get { return accessoryNumber; }
    }

    public Computers Computer
    {
        get { return computer; }
    }

    public Types Type
    {
        get { return type; }
    }

    public string Model
    {
        get { return model; }
    }

    public double Value
    {
        get { return value; }
    }

    public Accessories(int accessoryNumber, Computers computer, Types type, string model, double value)
    {
        this.accessoryNumber = accessoryNumber;
        this.computer = computer;
        this.type = type;
        this.model = model;
        this.value = value;
    }

    public void EditInfo(string model, double value)
    {
        this.model = model;
        this.value = value;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер комплектующего: " + accessoryNumber);
        Console.WriteLine("Компьютер: " + computer.Name);
        Console.WriteLine("Тип комплектующего: " + type.Name);
        Console.WriteLine("Модель: " + model);
        Console.WriteLine("Значение: " + value + " " + type.Unit);
    }
}

class NetworkSystem
{
    private Dictionary<int, Computers> computersList;
    private Dictionary<int, Rooms> roomsList;
    private Dictionary<int, Types> typesList;
    private Dictionary<int, Accessories> accessoriesList;

    public NetworkSystem()
    {
        computersList = new Dictionary<int, Computers>();
        roomsList = new Dictionary<int, Rooms>();
        typesList = new Dictionary<int, Types>();
        accessoriesList = new Dictionary<int, Accessories>();
    }

    public void AddRoom()
    {
        Console.Write("Номер комнаты: ");
        int number = int.Parse(Console.ReadLine()!);

        if (roomsList.ContainsKey(number))
        {
            Console.WriteLine("Комната с таким номером уже есть.");
            return;
        }

        Console.Write("Отдел: ");
        string department = Console.ReadLine()!;

        Console.Write("Ответственный сотрудник: ");
        string responsiblePerson = Console.ReadLine()!;

        Rooms room = new Rooms(number, department, responsiblePerson);
        roomsList.Add(number, room);

        Console.WriteLine("Комната добавлена.");
    }

    public void AddType()
    {
        Console.Write("Код типа комплектующего: ");
        int code = int.Parse(Console.ReadLine()!);

        if (typesList.ContainsKey(code))
        {
            Console.WriteLine("Тип с таким кодом уже есть.");
            return;
        }

        Console.Write("Название типа: ");
        string name = Console.ReadLine()!;

        Console.Write("Единица измерения: ");
        string unit = Console.ReadLine()!;

        Types type = new Types(code, name, unit);
        typesList.Add(code, type);

        Console.WriteLine("Тип комплектующего добавлен.");
    }

    public void AddComputer()
    {
        Console.Write("Инвентарный номер компьютера: ");
        int number = int.Parse(Console.ReadLine()!);

        if (computersList.ContainsKey(number))
        {
            Console.WriteLine("Компьютер с таким номером уже есть.");
            return;
        }

        Console.Write("Название компьютера: ");
        string name = Console.ReadLine()!;

        Console.Write("IP-адрес: ");
        string ipAddress = Console.ReadLine()!;

        Computers computer = new Computers(number, name, ipAddress);

        Console.Write("Номер комнаты: ");
        int roomNumber = int.Parse(Console.ReadLine()!);

        if (roomsList.ContainsKey(roomNumber))
        {
            computer.SetRoom(roomsList[roomNumber]);
        }
        else
        {
            Console.WriteLine("Комната не найдена, компьютер добавлен без комнаты.");
        }

        computersList.Add(number, computer);

        Console.WriteLine("Компьютер добавлен.");
    }

    public void AddAccessory()
    {
        Console.Write("Номер комплектующего: ");
        int accessoryNumber = int.Parse(Console.ReadLine()!);

        if (accessoriesList.ContainsKey(accessoryNumber))
        {
            Console.WriteLine("Комплектующее с таким номером уже есть.");
            return;
        }

        Console.Write("Инвентарный номер компьютера: ");
        int computerNumber = int.Parse(Console.ReadLine()!);

        if (!computersList.ContainsKey(computerNumber))
        {
            Console.WriteLine("Компьютер не найден.");
            return;
        }

        Console.Write("Код типа комплектующего: ");
        int typeCode = int.Parse(Console.ReadLine()!);

        if (!typesList.ContainsKey(typeCode))
        {
            Console.WriteLine("Тип комплектующего не найден.");
            return;
        }

        Console.Write("Модель комплектующего: ");
        string model = Console.ReadLine()!;

        Console.Write("Значение характеристики: ");
        double value = double.Parse(Console.ReadLine()!);

        Accessories accessory = new Accessories(
            accessoryNumber,
            computersList[computerNumber],
            typesList[typeCode],
            model,
            value
        );

        accessoriesList.Add(accessoryNumber, accessory);

        Console.WriteLine("Комплектующее добавлено.");
    }

    public void EditComputer()
    {
        Console.Write("Инвентарный номер компьютера: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!computersList.ContainsKey(number))
        {
            Console.WriteLine("Компьютер не найден.");
            return;
        }

        Console.Write("Новое название компьютера: ");
        string name = Console.ReadLine()!;

        Console.Write("Новый IP-адрес: ");
        string ipAddress = Console.ReadLine()!;

        computersList[number].EditInfo(name, ipAddress);

        Console.WriteLine("Данные компьютера изменены.");
    }

    public void EditRoom()
    {
        Console.Write("Номер комнаты: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!roomsList.ContainsKey(number))
        {
            Console.WriteLine("Комната не найдена.");
            return;
        }

        Console.Write("Новый отдел: ");
        string department = Console.ReadLine()!;

        Console.Write("Новый ответственный сотрудник: ");
        string responsiblePerson = Console.ReadLine()!;

        roomsList[number].EditInfo(department, responsiblePerson);

        Console.WriteLine("Данные комнаты изменены.");
    }

    public void EditType()
    {
        Console.Write("Код типа комплектующего: ");
        int code = int.Parse(Console.ReadLine()!);

        if (!typesList.ContainsKey(code))
        {
            Console.WriteLine("Тип комплектующего не найден.");
            return;
        }

        Console.Write("Новое название типа: ");
        string name = Console.ReadLine()!;

        Console.Write("Новая единица измерения: ");
        string unit = Console.ReadLine()!;

        typesList[code].EditInfo(name, unit);

        Console.WriteLine("Данные типа комплектующего изменены.");
    }

    public void EditAccessory()
    {
        Console.Write("Номер комплектующего: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!accessoriesList.ContainsKey(number))
        {
            Console.WriteLine("Комплектующее не найдено.");
            return;
        }

        Console.Write("Новая модель: ");
        string model = Console.ReadLine()!;

        Console.Write("Новое значение характеристики: ");
        double value = double.Parse(Console.ReadLine()!);

        accessoriesList[number].EditInfo(model, value);

        Console.WriteLine("Данные комплектующего изменены.");
    }

    public void ShowComputerInfo()
    {
        Console.Write("Инвентарный номер компьютера: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!computersList.ContainsKey(number))
        {
            Console.WriteLine("Компьютер не найден.");
            return;
        }

        computersList[number].PrintInfo();

        Console.WriteLine();
        Console.WriteLine("Комплектующие компьютера:");

        bool found = false;

        foreach (Accessories accessory in accessoriesList.Values)
        {
            if (accessory.Computer.InventoryNumber == number)
            {
                Console.WriteLine("----------------");
                accessory.PrintInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Комплектующие для компьютера не добавлены.");
        }
    }

    public void ShowRoomInfo()
    {
        Console.Write("Номер комнаты: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!roomsList.ContainsKey(number))
        {
            Console.WriteLine("Комната не найдена.");
            return;
        }

        roomsList[number].PrintInfo();

        Console.WriteLine();
        Console.WriteLine("Компьютеры в комнате:");

        bool found = false;

        foreach (Computers computer in computersList.Values)
        {
            if (computer.Room != null && computer.Room.Number == number)
            {
                Console.WriteLine("----------------");
                computer.PrintInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("В комнате пока нет компьютеров.");
        }
    }

    public void ShowTypeInfo()
    {
        Console.Write("Код типа комплектующего: ");
        int code = int.Parse(Console.ReadLine()!);

        if (!typesList.ContainsKey(code))
        {
            Console.WriteLine("Тип комплектующего не найден.");
            return;
        }

        typesList[code].PrintInfo();
    }

    public void ShowAccessoryInfo()
    {
        Console.Write("Номер комплектующего: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!accessoriesList.ContainsKey(number))
        {
            Console.WriteLine("Комплектующее не найдено.");
            return;
        }

        accessoriesList[number].PrintInfo();
    }

    public void ShowTotalByType()
    {
        Console.Write("Код типа комплектующего: ");
        int typeCode = int.Parse(Console.ReadLine()!);

        if (!typesList.ContainsKey(typeCode))
        {
            Console.WriteLine("Тип комплектующего не найден.");
            return;
        }

        double sum = 0;

        foreach (Accessories accessory in accessoriesList.Values)
        {
            if (accessory.Type.Code == typeCode)
            {
                sum += accessory.Value;
            }
        }

        Console.WriteLine("Суммарное значение по типу \"" + typesList[typeCode].Name + "\": " + sum + " " + typesList[typeCode].Unit);
    }

    public void ShowAllComputers()
    {
        if (computersList.Count == 0)
        {
            Console.WriteLine("Список компьютеров пуст.");
            return;
        }

        foreach (Computers computer in computersList.Values)
        {
            Console.WriteLine("----------------");
            computer.PrintInfo();
        }
    }

    public void ShowAllAccessories()
    {
        if (accessoriesList.Count == 0)
        {
            Console.WriteLine("Список комплектующих пуст.");
            return;
        }

        foreach (Accessories accessory in accessoriesList.Values)
        {
            Console.WriteLine("----------------");
            accessory.PrintInfo();
        }
    }
}

class Program
{
    static void Main()
    {
        NetworkSystem system = new NetworkSystem();
        int menu;

        do
        {
            Console.WriteLine();
            Console.WriteLine("Меню учета компьютеров в сети");
            Console.WriteLine("1 - добавить комнату");
            Console.WriteLine("2 - добавить тип комплектующего");
            Console.WriteLine("3 - добавить компьютер");
            Console.WriteLine("4 - добавить комплектующее");
            Console.WriteLine("5 - изменить компьютер");
            Console.WriteLine("6 - изменить комнату");
            Console.WriteLine("7 - изменить тип комплектующего");
            Console.WriteLine("8 - изменить комплектующее");
            Console.WriteLine("9 - посмотреть компьютер");
            Console.WriteLine("10 - посмотреть комнату");
            Console.WriteLine("11 - посмотреть тип комплектующего");
            Console.WriteLine("12 - посмотреть комплектующее");
            Console.WriteLine("13 - суммарная характеристика по типу");
            Console.WriteLine("14 - список компьютеров");
            Console.WriteLine("15 - список комплектующих");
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
                    system.AddType();
                    break;

                case 3:
                    system.AddComputer();
                    break;

                case 4:
                    system.AddAccessory();
                    break;

                case 5:
                    system.EditComputer();
                    break;

                case 6:
                    system.EditRoom();
                    break;

                case 7:
                    system.EditType();
                    break;

                case 8:
                    system.EditAccessory();
                    break;

                case 9:
                    system.ShowComputerInfo();
                    break;

                case 10:
                    system.ShowRoomInfo();
                    break;

                case 11:
                    system.ShowTypeInfo();
                    break;

                case 12:
                    system.ShowAccessoryInfo();
                    break;

                case 13:
                    system.ShowTotalByType();
                    break;

                case 14:
                    system.ShowAllComputers();
                    break;

                case 15:
                    system.ShowAllAccessories();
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