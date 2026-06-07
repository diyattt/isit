using System;
using System.Collections.Generic;

class Goods
{
    private int article;
    private string name;
    private string category;
    private decimal price;

    public int Article
    {
        get { return article; }
    }

    public string Name
    {
        get { return name; }
    }

    public string Category
    {
        get { return category; }
    }

    public decimal Price
    {
        get { return price; }
    }

    public Goods(int article, string name, string category, decimal price)
    {
        this.article = article;
        this.name = name;
        this.category = category;
        this.price = price;
    }

    public void EditInfo(string name, string category, decimal price)
    {
        this.name = name;
        this.category = category;
        this.price = price;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Артикул товара: " + article);
        Console.WriteLine("Название: " + name);
        Console.WriteLine("Категория: " + category);
        Console.WriteLine("Цена: " + price);
    }
}

class Stores
{
    private int number;
    private string address;
    private string storeType;

    public int Number
    {
        get { return number; }
    }

    public string Address
    {
        get { return address; }
    }

    public string StoreType
    {
        get { return storeType; }
    }

    public Stores(int number, string address, string storeType)
    {
        this.number = number;
        this.address = address;
        this.storeType = storeType;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер склада: " + number);
        Console.WriteLine("Адрес: " + address);
        Console.WriteLine("Тип склада: " + storeType);
    }
}

class Storekeepers
{
    private int personnelNumber;
    private string fullName;
    private string phone;
    private Stores? store;

    public int PersonnelNumber
    {
        get { return personnelNumber; }
    }

    public string FullName
    {
        get { return fullName; }
    }

    public string Phone
    {
        get { return phone; }
    }

    public Stores? Store
    {
        get { return store; }
    }

    public Storekeepers(int personnelNumber, string fullName, string phone)
    {
        this.personnelNumber = personnelNumber;
        this.fullName = fullName;
        this.phone = phone;
        this.store = null;
    }

    public void SetStore(Stores store)
    {
        this.store = store;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Табельный номер: " + personnelNumber);
        Console.WriteLine("ФИО: " + fullName);
        Console.WriteLine("Телефон: " + phone);

        if (store == null)
        {
            Console.WriteLine("Склад: не назначен");
        }
        else
        {
            Console.WriteLine("Склад: №" + store.Number + ", " + store.Address);
        }
    }
}

class GoodsInStores
{
    private Goods goods;
    private Stores store;
    private int amount;
    private DateTime dateIn;

    public Goods Goods
    {
        get { return goods; }
    }

    public Stores Store
    {
        get { return store; }
    }

    public int Amount
    {
        get { return amount; }
    }

    public DateTime DateIn
    {
        get { return dateIn; }
    }

    public GoodsInStores(Goods goods, Stores store, int amount)
    {
        this.goods = goods;
        this.store = store;
        this.amount = amount;
        this.dateIn = DateTime.Now;
    }

    public void AddAmount(int amount)
    {
        this.amount += amount;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Товар: " + goods.Name);
        Console.WriteLine("Артикул: " + goods.Article);
        Console.WriteLine("Склад: №" + store.Number);
        Console.WriteLine("Количество: " + amount);
        Console.WriteLine("Дата поступления: " + dateIn.ToShortDateString());
    }
}

class WarehouseSystem
{
    private Dictionary<int, Goods> goodsList;
    private Dictionary<int, Stores> storesList;
    private Dictionary<int, Storekeepers> storekeepersList;
    private List<GoodsInStores> goodsInStoresList;

    public WarehouseSystem()
    {
        goodsList = new Dictionary<int, Goods>();
        storesList = new Dictionary<int, Stores>();
        storekeepersList = new Dictionary<int, Storekeepers>();
        goodsInStoresList = new List<GoodsInStores>();
    }

    public void AddGoods()
    {
        Console.Write("Артикул товара: ");
        int article = int.Parse(Console.ReadLine()!);

        if (goodsList.ContainsKey(article))
        {
            Console.WriteLine("Товар с таким артикулом уже есть.");
            return;
        }

        Console.Write("Название товара: ");
        string name = Console.ReadLine()!;

        Console.Write("Категория товара: ");
        string category = Console.ReadLine()!;

        Console.Write("Цена товара: ");
        decimal price = decimal.Parse(Console.ReadLine()!);

        Goods goods = new Goods(article, name, category, price);
        goodsList.Add(article, goods);

        Console.WriteLine("Товар добавлен.");
    }

    public void AddStore()
    {
        Console.Write("Номер склада: ");
        int number = int.Parse(Console.ReadLine()!);

        if (storesList.ContainsKey(number))
        {
            Console.WriteLine("Склад с таким номером уже есть.");
            return;
        }

        Console.Write("Адрес склада: ");
        string address = Console.ReadLine()!;

        Console.Write("Тип склада: ");
        string storeType = Console.ReadLine()!;

        Stores store = new Stores(number, address, storeType);
        storesList.Add(number, store);

        Console.WriteLine("Склад добавлен.");
    }

    public void AddStorekeeper()
    {
        Console.Write("Табельный номер кладовщика: ");
        int number = int.Parse(Console.ReadLine()!);

        if (storekeepersList.ContainsKey(number))
        {
            Console.WriteLine("Кладовщик с таким номером уже есть.");
            return;
        }

        Console.Write("ФИО кладовщика: ");
        string fullName = Console.ReadLine()!;

        Console.Write("Телефон: ");
        string phone = Console.ReadLine()!;

        Storekeepers storekeeper = new Storekeepers(number, fullName, phone);
        storekeepersList.Add(number, storekeeper);

        Console.WriteLine("Кладовщик добавлен.");
    }

    public void EditGoods()
    {
        Console.Write("Введите артикул товара: ");
        int article = int.Parse(Console.ReadLine()!);

        if (!goodsList.ContainsKey(article))
        {
            Console.WriteLine("Товар не найден.");
            return;
        }

        Console.Write("Новое название: ");
        string name = Console.ReadLine()!;

        Console.Write("Новая категория: ");
        string category = Console.ReadLine()!;

        Console.Write("Новая цена: ");
        decimal price = decimal.Parse(Console.ReadLine()!);

        goodsList[article].EditInfo(name, category, price);

        Console.WriteLine("Характеристики товара изменены.");
    }

    public void AddGoodsToStore()
    {
        Console.Write("Артикул товара: ");
        int article = int.Parse(Console.ReadLine()!);

        if (!goodsList.ContainsKey(article))
        {
            Console.WriteLine("Товар не найден.");
            return;
        }

        Console.Write("Номер склада: ");
        int storeNumber = int.Parse(Console.ReadLine()!);

        if (!storesList.ContainsKey(storeNumber))
        {
            Console.WriteLine("Склад не найден.");
            return;
        }

        Console.Write("Количество товара: ");
        int amount = int.Parse(Console.ReadLine()!);

        if (amount <= 0)
        {
            Console.WriteLine("Количество должно быть больше нуля.");
            return;
        }

        Goods goods = goodsList[article];
        Stores store = storesList[storeNumber];

        GoodsInStores existingRecord = null!;

        foreach (GoodsInStores item in goodsInStoresList)
        {
            if (item.Goods.Article == article && item.Store.Number == storeNumber)
            {
                existingRecord = item;
                break;
            }
        }

        if (existingRecord == null)
        {
            GoodsInStores newRecord = new GoodsInStores(goods, store, amount);
            goodsInStoresList.Add(newRecord);
        }
        else
        {
            existingRecord.AddAmount(amount);
        }

        Console.WriteLine("Поступление товара записано.");
    }

    public void ConnectStorekeeperAndStore()
    {
        Console.Write("Табельный номер кладовщика: ");
        int storekeeperNumber = int.Parse(Console.ReadLine()!);

        if (!storekeepersList.ContainsKey(storekeeperNumber))
        {
            Console.WriteLine("Кладовщик не найден.");
            return;
        }

        Console.Write("Номер склада: ");
        int storeNumber = int.Parse(Console.ReadLine()!);

        if (!storesList.ContainsKey(storeNumber))
        {
            Console.WriteLine("Склад не найден.");
            return;
        }

        Storekeepers storekeeper = storekeepersList[storekeeperNumber];
        Stores store = storesList[storeNumber];

        storekeeper.SetStore(store);

        Console.WriteLine("Кладовщик закреплен за складом.");
    }

    public void ShowGoodsInfo()
    {
        Console.Write("Введите артикул товара: ");
        int article = int.Parse(Console.ReadLine()!);

        if (!goodsList.ContainsKey(article))
        {
            Console.WriteLine("Товар не найден.");
            return;
        }

        goodsList[article].PrintInfo();

        Console.WriteLine();
        Console.WriteLine("Наличие на складах:");

        bool found = false;

        foreach (GoodsInStores item in goodsInStoresList)
        {
            if (item.Goods.Article == article)
            {
                Console.WriteLine("----------------");
                item.PrintInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Этот товар пока не поступал на склады.");
        }
    }

    public void ShowStoreInfo()
    {
        Console.Write("Введите номер склада: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!storesList.ContainsKey(number))
        {
            Console.WriteLine("Склад не найден.");
            return;
        }

        storesList[number].PrintInfo();

        Console.WriteLine();
        Console.WriteLine("Товары на складе:");

        bool foundGoods = false;

        foreach (GoodsInStores item in goodsInStoresList)
        {
            if (item.Store.Number == number)
            {
                Console.WriteLine("----------------");
                item.PrintInfo();
                foundGoods = true;
            }
        }

        if (!foundGoods)
        {
            Console.WriteLine("На складе пока нет товаров.");
        }

        Console.WriteLine();
        Console.WriteLine("Кладовщики склада:");

        bool foundKeeper = false;

        foreach (Storekeepers keeper in storekeepersList.Values)
        {
            if (keeper.Store != null && keeper.Store.Number == number)
            {
                Console.WriteLine("----------------");
                keeper.PrintInfo();
                foundKeeper = true;
            }
        }

        if (!foundKeeper)
        {
            Console.WriteLine("За складом пока не закреплены кладовщики.");
        }
    }

    public void ShowStorekeeperInfo()
    {
        Console.Write("Введите табельный номер кладовщика: ");
        int number = int.Parse(Console.ReadLine()!);

        if (!storekeepersList.ContainsKey(number))
        {
            Console.WriteLine("Кладовщик не найден.");
            return;
        }

        storekeepersList[number].PrintInfo();
    }

    public void ShowAllGoods()
    {
        if (goodsList.Count == 0)
        {
            Console.WriteLine("Список товаров пуст.");
            return;
        }

        foreach (Goods goods in goodsList.Values)
        {
            Console.WriteLine("----------------");
            goods.PrintInfo();
        }
    }

    public void ShowAllStores()
    {
        if (storesList.Count == 0)
        {
            Console.WriteLine("Список складов пуст.");
            return;
        }

        foreach (Stores store in storesList.Values)
        {
            Console.WriteLine("----------------");
            store.PrintInfo();
        }
    }
}

class Program
{
    static void Main()
    {
        WarehouseSystem system = new WarehouseSystem();
        int menu;

        do
        {
            Console.WriteLine();
            Console.WriteLine("Меню складского учета");
            Console.WriteLine("1 - добавить товар");
            Console.WriteLine("2 - добавить склад");
            Console.WriteLine("3 - добавить кладовщика");
            Console.WriteLine("4 - изменить данные товара");
            Console.WriteLine("5 - записать поступление товара");
            Console.WriteLine("6 - закрепить кладовщика за складом");
            Console.WriteLine("7 - посмотреть товар");
            Console.WriteLine("8 - посмотреть склад");
            Console.WriteLine("9 - посмотреть кладовщика");
            Console.WriteLine("10 - список товаров");
            Console.WriteLine("11 - список складов");
            Console.WriteLine("0 - завершить работу");
            Console.Write("Введите номер пункта: ");

            menu = int.Parse(Console.ReadLine()!);
            Console.WriteLine();

            switch (menu)
            {
                case 1:
                    system.AddGoods();
                    break;

                case 2:
                    system.AddStore();
                    break;

                case 3:
                    system.AddStorekeeper();
                    break;

                case 4:
                    system.EditGoods();
                    break;

                case 5:
                    system.AddGoodsToStore();
                    break;

                case 6:
                    system.ConnectStorekeeperAndStore();
                    break;

                case 7:
                    system.ShowGoodsInfo();
                    break;

                case 8:
                    system.ShowStoreInfo();
                    break;

                case 9:
                    system.ShowStorekeeperInfo();
                    break;

                case 10:
                    system.ShowAllGoods();
                    break;

                case 11:
                    system.ShowAllStores();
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