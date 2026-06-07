using System;
using System.Collections.Generic;

class Books
{
    private int id;
    private string title;
    private string author;
    private int year;
    private bool isAvailable;

    public int Id
    {
        get { return id; }
    }

    public string Title
    {
        get { return title; }
    }

    public string Author
    {
        get { return author; }
    }

    public int Year
    {
        get { return year; }
    }

    public bool IsAvailable
    {
        get { return isAvailable; }
    }

    public Books(int id, string title, string author, int year)
    {
        this.id = id;
        this.title = title;
        this.author = author;
        this.year = year;
        this.isAvailable = true;
    }

    public void GiveBook()
    {
        isAvailable = false;
    }

    public void TakeBookBack()
    {
        isAvailable = true;
    }

    public void PrintInfo()
    {
        Console.WriteLine("ID: " + id);
        Console.WriteLine("Название: " + title);
        Console.WriteLine("Автор: " + author);
        Console.WriteLine("Год издания: " + year);

        if (isAvailable)
        {
            Console.WriteLine("Статус: книга доступна");
        }
        else
        {
            Console.WriteLine("Статус: книга выдана");
        }
    }
}

class Readers
{
    private int id;
    private string fullName;
    private string phone;

    public int Id
    {
        get { return id; }
    }

    public string FullName
    {
        get { return fullName; }
    }

    public string Phone
    {
        get { return phone; }
    }

    public Readers(int id, string fullName, string phone)
    {
        this.id = id;
        this.fullName = fullName;
        this.phone = phone;
    }

    public void PrintInfo()
    {
        Console.WriteLine("ID читателя: " + id);
        Console.WriteLine("ФИО: " + fullName);
        Console.WriteLine("Телефон: " + phone);
    }
}

class IssBooks
{
    private Books book;
    private Readers reader;
    private DateTime issueDate;

    public Books Book
    {
        get { return book; }
    }

    public Readers Reader
    {
        get { return reader; }
    }

    public DateTime IssueDate
    {
        get { return issueDate; }
    }

    public IssBooks(Books book, Readers reader)
    {
        this.book = book;
        this.reader = reader;
        this.issueDate = DateTime.Now;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Книга: " + book.Title);
        Console.WriteLine("Читатель: " + reader.FullName);
        Console.WriteLine("Дата выдачи: " + issueDate.ToShortDateString());
    }
}

class RetBooks
{
    private Books book;
    private Readers reader;
    private DateTime returnDate;

    public Books Book
    {
        get { return book; }
    }

    public Readers Reader
    {
        get { return reader; }
    }

    public DateTime ReturnDate
    {
        get { return returnDate; }
    }

    public RetBooks(Books book, Readers reader)
    {
        this.book = book;
        this.reader = reader;
        this.returnDate = DateTime.Now;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Книга: " + book.Title);
        Console.WriteLine("Читатель: " + reader.FullName);
        Console.WriteLine("Дата возврата: " + returnDate.ToShortDateString());
    }
}

class Library
{
    private Dictionary<int, Books> books;
    private Dictionary<int, Readers> readers;
    private List<IssBooks> issBooks;
    private List<RetBooks> retBooks;

    public Library()
    {
        books = new Dictionary<int, Books>();
        readers = new Dictionary<int, Readers>();
        issBooks = new List<IssBooks>();
        retBooks = new List<RetBooks>();
    }

    public void AddBook()
    {
        Console.Write("ID книги: ");
        int id = int.Parse(Console.ReadLine()!);

        if (books.ContainsKey(id))
        {
            Console.WriteLine("Такая книга уже есть в списке.");
            return;
        }

        Console.Write("Название: ");
        string title = Console.ReadLine()!;

        Console.Write("Автор: ");
        string author = Console.ReadLine()!;

        Console.Write("Год издания: ");
        int year = int.Parse(Console.ReadLine()!);

        Books book = new Books(id, title, author, year);
        books.Add(id, book);

        Console.WriteLine("Книга добавлена.");
    }

    public void AddReader()
    {
        Console.Write("ID читателя: ");
        int id = int.Parse(Console.ReadLine()!);

        if (readers.ContainsKey(id))
        {
            Console.WriteLine("Читатель с таким ID уже есть.");
            return;
        }

        Console.Write("ФИО: ");
        string fullName = Console.ReadLine()!;

        Console.Write("Телефон: ");
        string phone = Console.ReadLine()!;

        Readers reader = new Readers(id, fullName, phone);
        readers.Add(id, reader);

        Console.WriteLine("Читатель добавлен.");
    }

    public void GiveBookToReader()
    {
        Console.Write("Введите ID книги: ");
        int bookId = int.Parse(Console.ReadLine()!);

        if (!books.ContainsKey(bookId))
        {
            Console.WriteLine("Книга не найдена.");
            return;
        }

        Console.Write("Введите ID читателя: ");
        int readerId = int.Parse(Console.ReadLine()!);

        if (!readers.ContainsKey(readerId))
        {
            Console.WriteLine("Читатель не найден.");
            return;
        }

        Books book = books[bookId];
        Readers reader = readers[readerId];

        if (!book.IsAvailable)
        {
            Console.WriteLine("Эта книга уже выдана.");
            return;
        }

        book.GiveBook();

        IssBooks newIssue = new IssBooks(book, reader);
        issBooks.Add(newIssue);

        Console.WriteLine("Выдача книги записана.");
    }

    public void ReturnBookFromReader()
    {
        Console.Write("Введите ID книги: ");
        int bookId = int.Parse(Console.ReadLine()!);

        if (!books.ContainsKey(bookId))
        {
            Console.WriteLine("Книга не найдена.");
            return;
        }

        Console.Write("Введите ID читателя: ");
        int readerId = int.Parse(Console.ReadLine()!);

        if (!readers.ContainsKey(readerId))
        {
            Console.WriteLine("Читатель не найден.");
            return;
        }

        Books book = books[bookId];
        Readers reader = readers[readerId];

        if (book.IsAvailable)
        {
            Console.WriteLine("Эта книга сейчас не числится выданной.");
            return;
        }

        book.TakeBookBack();

        RetBooks newReturn = new RetBooks(book, reader);
        retBooks.Add(newReturn);

        Console.WriteLine("Возврат книги записан.");
    }

    public void ShowBookInfo()
    {
        Console.Write("Введите ID книги: ");
        int id = int.Parse(Console.ReadLine()!);

        if (!books.ContainsKey(id))
        {
            Console.WriteLine("Книга не найдена.");
            return;
        }

        Console.WriteLine();
        books[id].PrintInfo();

        Console.WriteLine();
        Console.WriteLine("Записи о выдаче этой книги:");

        bool hasIssues = false;

        foreach (IssBooks item in issBooks)
        {
            if (item.Book.Id == id)
            {
                Console.WriteLine("----------------");
                item.PrintInfo();
                hasIssues = true;
            }
        }

        if (!hasIssues)
        {
            Console.WriteLine("Записей о выдаче нет.");
        }
    }

    public void ShowReaderInfo()
    {
        Console.Write("Введите ID читателя: ");
        int id = int.Parse(Console.ReadLine()!);

        if (!readers.ContainsKey(id))
        {
            Console.WriteLine("Читатель не найден.");
            return;
        }

        Console.WriteLine();
        readers[id].PrintInfo();

        Console.WriteLine();
        Console.WriteLine("Книги, которые выдавались читателю:");

        bool hasBooks = false;

        foreach (IssBooks item in issBooks)
        {
            if (item.Reader.Id == id)
            {
                Console.WriteLine("----------------");
                item.PrintInfo();
                hasBooks = true;
            }
        }

        if (!hasBooks)
        {
            Console.WriteLine("У читателя пока нет записей о выдаче книг.");
        }
    }

    public void ShowAllBooks()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("Список книг пуст.");
            return;
        }

        foreach (Books book in books.Values)
        {
            Console.WriteLine("----------------");
            book.PrintInfo();
        }
    }

    public void ShowReturnedBooks()
    {
        if (retBooks.Count == 0)
        {
            Console.WriteLine("Записей о возврате пока нет.");
            return;
        }

        foreach (RetBooks item in retBooks)
        {
            Console.WriteLine("----------------");
            item.PrintInfo();
        }
    }
}

class Program
{
    static void Main()
    {
        Library library = new Library();
        int menu;

        do
        {
            Console.WriteLine();
            Console.WriteLine("Библиотека");
            Console.WriteLine("1. Добавить книгу");
            Console.WriteLine("2. Добавить читателя");
            Console.WriteLine("3. Выдать книгу");
            Console.WriteLine("4. Вернуть книгу");
            Console.WriteLine("5. Информация о книге");
            Console.WriteLine("6. Информация о читателе");
            Console.WriteLine("7. Показать все книги");
            Console.WriteLine("8. Показать возвраты");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");

            menu = int.Parse(Console.ReadLine()!);
            Console.WriteLine();

            switch (menu)
            {
                case 1:
                    library.AddBook();
                    break;

                case 2:
                    library.AddReader();
                    break;

                case 3:
                    library.GiveBookToReader();
                    break;

                case 4:
                    library.ReturnBookFromReader();
                    break;

                case 5:
                    library.ShowBookInfo();
                    break;

                case 6:
                    library.ShowReaderInfo();
                    break;

                case 7:
                    library.ShowAllBooks();
                    break;

                case 8:
                    library.ShowReturnedBooks();
                    break;

                case 0:
                    Console.WriteLine("Программа завершена.");
                    break;

                default:
                    Console.WriteLine("Такого пункта нет.");
                    break;
            }

        } while (menu != 0);
    }
}