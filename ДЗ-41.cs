using System;
using System.Collections.Generic;
using System.Linq;

public class Book
{
    private string _title;
    private string _author;
    private int _year;
    private string _genre;
    private int _pages;

    public Book(string title, string author, int year, string genre = "", int pages = 0)
    {
        _title = title;
        _author = author;
        _year = year;
        _genre = genre;
        _pages = pages;
    }

    public string Title => _title;
    public string Author => _author;
    public int Year => _year;
    public string Genre => _genre;
    public int Pages => _pages;

    public void Display()
    {
        Console.WriteLine($"Название: {_title}");
        Console.WriteLine($"Автор: {_author}");
        Console.WriteLine($"Год выпуска: {_year}");

        if (!string.IsNullOrEmpty(_genre))
        {
            Console.WriteLine($"Жанр: {_genre}");
        }

        if (_pages > 0)
        {
            Console.WriteLine($"Количество страниц: {_pages}");
        }

        Console.WriteLine(new string('-', 30));
    }

    public override string ToString()
    {
        string info = $"{_title} - {_author} ({_year})";

        if (!string.IsNullOrEmpty(_genre))
        {
            info += $", Жанр: {_genre}";
        }

        if (_pages > 0)
        {
            info += $", Страниц: {_pages}";
        }

        return info;
    }

    public bool MatchesTitle(string searchTitle)
    {
        return _title.IndexOf(searchTitle, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    public bool MatchesAuthor(string searchAuthor)
    {
        return _author.IndexOf(searchAuthor, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    public bool MatchesYear(int searchYear)
    {
        return _year == searchYear;
    }

    public bool MatchesYearRange(int startYear, int endYear)
    {
        return _year >= startYear && _year <= endYear;
    }
}

public class BookStorage
{
    private List<Book> _books;

    public BookStorage()
    {
        _books = new List<Book>();
    }

    public int Count => _books.Count;

    public void AddBook(Book book)
    {
        if (book != null)
        {
            _books.Add(book);
        }
    }

    public bool RemoveBook(string title, string author)
    {
        Book bookToRemove = _books.FirstOrDefault(book =>
            book.Title.Equals(title, StringComparison.OrdinalIgnoreCase) &&
            book.Author.Equals(author, StringComparison.OrdinalIgnoreCase));

        if (bookToRemove != null)
        {
            _books.Remove(bookToRemove);
            return true;
        }

        return false;
    }

    public void DisplayAllBooks()
    {
        if (_books.Count == 0)
        {
            Console.WriteLine("В хранилище нет книг.");
            return;
        }

        Console.WriteLine($"Всего книг в хранилище: {_books.Count}\n");

        for (int i = 0; i < _books.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            _books[i].Display();
        }
    }

    public List<Book> SearchByTitle(string title)
    {
        return _books.Where(book => book.MatchesTitle(title)).ToList();
    }

    public List<Book> SearchByAuthor(string author)
    {
        return _books.Where(book => book.MatchesAuthor(author)).ToList();
    }

    public List<Book> SearchByYear(int year)
    {
        return _books.Where(book => book.MatchesYear(year)).ToList();
    }

    public List<Book> SearchByYearRange(int startYear, int endYear)
    {
        return _books.Where(book => book.MatchesYearRange(startYear, endYear)).ToList();
    }
}

public class BookLibraryInterface
{
    private const string CommandAddBook = "1";
    private const string CommandRemoveBook = "2";
    private const string CommandShowAll = "3";
    private const string CommandSearch = "4";
    private const string CommandExit = "0";

    private const string SearchByTitle = "1";
    private const string SearchByAuthor = "2";
    private const string SearchByYear = "3";
    private const string SearchByYearRange = "4";

    private const string BookAddedMessage = "Книга успешно добавлена.";
    private const string BookRemovedMessage = "Книга успешно удалена.";
    private const string BookNotFoundMessage = "Книга не найдена.";
    private const string InvalidChoiceMessage = "Неверный выбор. Попробуйте снова.";
    private const string FarewellMessage = "Выход из программы. До свидания!";
    private const string NoBooksFoundMessage = "Книги по запросу не найдены.";
    private const string BooksFoundMessage = "Найдено книг: {0}";
    private const string EnterTitleMessage = "Введите название книги: ";
    private const string EnterAuthorMessage = "Введите автора книги: ";
    private const string EnterYearMessage = "Введите год выпуска: ";
    private const string EnterGenreMessage = "Введите жанр (необязательно, нажмите Enter чтобы пропустить): ";
    private const string EnterPagesMessage = "Введите количество страниц (необязательно, 0 чтобы пропустить): ";
    private const string InvalidYearMessage = "Ошибка: год должен быть положительным числом!";
    private const string InvalidPagesMessage = "Ошибка: количество страниц должно быть положительным числом!";
    private const string SearchTitlePrompt = "Введите название для поиска: ";
    private const string SearchAuthorPrompt = "Введите автора для поиска: ";
    private const string SearchYearPrompt = "Введите год для поиска: ";
    private const string SearchStartYearPrompt = "Введите начальный год: ";
    private const string SearchEndYearPrompt = "Введите конечный год: ";

    private BookStorage _bookStorage;
    private bool _isRunning;

    public BookLibraryInterface()
    {
        _bookStorage = new BookStorage();
        _isRunning = true;
    }

    public void Run()
    {
        Console.WriteLine("=== БИБЛИОТЕКА КНИГ ===");
        ProcessMainLoop();
    }

    private void ProcessMainLoop()
    {
        while (_isRunning)
        {
            ShowMainMenu();
            ProcessMainCommand();
        }
    }

    private void ShowMainMenu()
    {
        Console.WriteLine("\n=== ГЛАВНОЕ МЕНЮ ===");
        Console.WriteLine($"{CommandAddBook}. Добавить книгу");
        Console.WriteLine($"{CommandRemoveBook}. Удалить книгу");
        Console.WriteLine($"{CommandShowAll}. Показать все книги");
        Console.WriteLine($"{CommandSearch}. Поиск книг");
        Console.WriteLine($"{CommandExit}. Выход");
        Console.Write("\nВыберите действие: ");
    }

    private void ProcessMainCommand()
    {
        string command = Console.ReadLine();

        switch (command)
        {
            case CommandAddBook:
                ProcessAddBook();
                break;

            case CommandRemoveBook:
                ProcessRemoveBook();
                break;

            case CommandShowAll:
                ProcessShowAllBooks();
                break;

            case CommandSearch:
                ProcessSearchMenu();
                break;

            case CommandExit:
                ProcessExit();
                break;

            default:
                ProcessInvalidCommand();
                break;
        }
    }

    private void ProcessAddBook()
    {
        Console.WriteLine("\n=== ДОБАВЛЕНИЕ НОВОЙ КНИГИ ===");

        string title = GetInput(EnterTitleMessage, true);
        string author = GetInput(EnterAuthorMessage, true);
        int year = GetValidatedInteger(EnterYearMessage, InvalidYearMessage, 1, 9999);
        string genre = GetInput(EnterGenreMessage, false);
        int pages = GetValidatedInteger(EnterPagesMessage, InvalidPagesMessage, 0, 10000);

        Book newBook = new Book(title, author, year, genre, pages);
        _bookStorage.AddBook(newBook);

        Console.WriteLine(BookAddedMessage);
    }

    private void ProcessRemoveBook()
    {
        if (_bookStorage.Count == 0)
        {
            Console.WriteLine("\nВ хранилище нет книг для удаления.");
            return;
        }

        Console.WriteLine("\n=== УДАЛЕНИЕ КНИГИ ===");

        string title = GetInput(EnterTitleMessage, true);
        string author = GetInput(EnterAuthorMessage, true);

        bool isRemoved = _bookStorage.RemoveBook(title, author);

        Console.WriteLine(isRemoved ? BookRemovedMessage : BookNotFoundMessage);
    }

    private void ProcessShowAllBooks()
    {
        Console.WriteLine("\n=== ВСЕ КНИГИ В ХРАНИЛИЩЕ ===");
        _bookStorage.DisplayAllBooks();
    }

    private void ProcessSearchMenu()
    {
        if (_bookStorage.Count == 0)
        {
            Console.WriteLine("\nВ хранилище нет книг для поиска.");
            return;
        }

        Console.WriteLine("\n=== ПОИСК КНИГ ===");
        Console.WriteLine($"{SearchByTitle}. По названию");
        Console.WriteLine($"{SearchByAuthor}. По автору");
        Console.WriteLine($"{SearchByYear}. По году выпуска");
        Console.WriteLine($"{SearchByYearRange}. По диапазону лет");
        Console.Write("\nВыберите тип поиска: ");

        string searchType = Console.ReadLine();
        ProcessSearchCommand(searchType);
    }

    private void ProcessSearchCommand(string searchType)
    {
        List<Book> searchResults = new List<Book>();

        switch (searchType)
        {
            case SearchByTitle:
                searchResults = ProcessSearchByTitle();
                break;

            case SearchByAuthor:
                searchResults = ProcessSearchByAuthor();
                break;

            case SearchByYear:
                searchResults = ProcessSearchByYear();
                break;

            case SearchByYearRange:
                searchResults = ProcessSearchByYearRange();
                break;

            default:
                Console.WriteLine(InvalidChoiceMessage);
                return;
        }

        DisplaySearchResults(searchResults);
    }

    private List<Book> ProcessSearchByTitle()
    {
        string title = GetInput(SearchTitlePrompt, true);
        return _bookStorage.SearchByTitle(title);
    }

    private List<Book> ProcessSearchByAuthor()
    {
        string author = GetInput(SearchAuthorPrompt, true);
        return _bookStorage.SearchByAuthor(author);
    }

    private List<Book> ProcessSearchByYear()
    {
        int year = GetValidatedInteger(SearchYearPrompt, InvalidYearMessage, 1, 9999);
        return _bookStorage.SearchByYear(year);
    }

    private List<Book> ProcessSearchByYearRange()
    {
        int startYear = GetValidatedInteger(SearchStartYearPrompt, InvalidYearMessage, 1, 9999);
        int endYear = GetValidatedInteger(SearchEndYearPrompt, InvalidYearMessage, startYear, 9999);
        return _bookStorage.SearchByYearRange(startYear, endYear);
    }

    private void DisplaySearchResults(List<Book> results)
    {
        Console.WriteLine();

        if (results.Count == 0)
        {
            Console.WriteLine(NoBooksFoundMessage);
            return;
        }

        Console.WriteLine(string.Format(BooksFoundMessage, results.Count));

        for (int i = 0; i < results.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            results[i].Display();
        }
    }

    private void ProcessExit()
    {
        Console.WriteLine(FarewellMessage);
        _isRunning = false;
    }

    private void ProcessInvalidCommand()
    {
        Console.WriteLine(InvalidChoiceMessage);
    }

    private string GetInput(string prompt, bool isRequired)
    {
        string input;

        do
        {
            Console.Write(prompt);
            input = Console.ReadLine().Trim();

            if (isRequired && string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Это поле обязательно для заполнения!");
            }
        }
        while (isRequired && string.IsNullOrEmpty(input));

        return input;
    }

    private int GetValidatedInteger(string prompt, string errorMessage, int minValue, int maxValue)
    {
        int result;

        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out result) && result >= minValue && result <= maxValue)
            {
                return result;
            }

            Console.WriteLine(errorMessage);
        }
    }
}

class Program
{
    static void Main()
    {
        BookLibraryInterface library = new BookLibraryInterface();
        library.Run();
    }
}