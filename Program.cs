using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Task1And2.Core
{
    public enum GameMode { VsComputer, VsPlayer }

    public class GameEngine
    {
        private readonly char[] _board = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        private readonly Random _random = new Random();
        public char CurrentPlayer { get; private set; }
        public GameMode Mode { get; }

        public GameEngine(GameMode mode)
        {
            Mode = mode;
            CurrentPlayer = _random.Next(2) == 0 ? 'X' : 'O';
        }

        public char[] GetBoard() => _board;

        public bool MakeMove(int cell)
        {
            if (cell < 1 || cell > 9 || _board[cell - 1] == 'X' || _board[cell - 1] == 'O')
                return false;

            _board[cell - 1] = CurrentPlayer;
            return true;
        }

        public int MakeComputerMove()
        {
            int cell;
            do
            {
                cell = _random.Next(1, 10);
            } while (!MakeMove(cell));

            return cell;
        }

        public void SwitchPlayer() => CurrentPlayer = (CurrentPlayer == 'X') ? 'O' : 'X';

        public bool CheckWin()
        {
            int[,] winCombinations = {
                {0, 1, 2}, {3, 4, 5}, {6, 7, 8},
                {0, 3, 6}, {1, 4, 7}, {2, 5, 8},
                {0, 4, 8}, {2, 4, 6}
            };

            for (int i = 0; i < winCombinations.GetLength(0); i++)
            {
                if (_board[winCombinations[i, 0]] == CurrentPlayer &&
                    _board[winCombinations[i, 1]] == CurrentPlayer &&
                    _board[winCombinations[i, 2]] == CurrentPlayer)
                    return true;
            }
            return false;
        }

        public bool CheckDraw()
        {
            foreach (char c in _board)
            {
                if (c != 'X' && c != 'O') return false;
            }
            return true;
        }
    }
}

namespace Task1And2.Runner
{
    using Task1And2.Core;

    public static class TicTacToeRunner
    {
        private static void DrawBoard(char[] board)
        {
            Console.WriteLine();
            Console.WriteLine($" {board[0]} | {board[1]} | {board[2]} ");
            Console.WriteLine("---+---+---");
            Console.WriteLine($" {board[3]} | {board[4]} | {board[5]} ");
            Console.WriteLine("---+---+---");
            Console.WriteLine($" {board[6]} | {board[7]} | {board[8]} ");
            Console.WriteLine();
        }

        private static void PlaySession(GameMode mode, string title)
        {
            Console.WriteLine($"=== {title} ===");
            GameEngine game = new GameEngine(mode);
            Console.WriteLine($"Першим ходить гравець '{game.CurrentPlayer}'.");

            while (true)
            {
                DrawBoard(game.GetBoard());

                if (mode == GameMode.VsComputer && game.CurrentPlayer == 'O')
                {
                    int aiCell = game.MakeComputerMove();
                    Console.WriteLine($"Комп'ютер ('O') обрав клітинку {aiCell}.");
                }
                else
                {
                    while (true)
                    {
                        Console.Write($"Хід гравця '{game.CurrentPlayer}' (1-9): ");
                        if (int.TryParse(Console.ReadLine(), out int cell) && game.MakeMove(cell))
                            break;

                        Console.WriteLine("Некоректний хід. Спробуйте ще раз.");
                    }
                }

                if (game.CheckWin())
                {
                    DrawBoard(game.GetBoard());
                    Console.WriteLine($"Переміг гравець '{game.CurrentPlayer}'!");
                    break;
                }

                if (game.CheckDraw())
                {
                    DrawBoard(game.GetBoard());
                    Console.WriteLine("Нічия!");
                    break;
                }

                game.SwitchPlayer();
            }
        }

        public static void Run()
        {
            PlaySession(GameMode.VsComputer, "Завдання 1: Хрестики-Нолики проти комп'ютера");
            Console.WriteLine();
            PlaySession(GameMode.VsPlayer, "Завдання 2: Хрестики-Нолики для двох гравців");
        }
    }
}

namespace Task3And4.Dictionary
{
    public static class MorseCodeMap
    {
        public static readonly Dictionary<char, string> TextToMorse = new Dictionary<char, string>
        {
            {'A', ".-"}, {'B', "-..."}, {'C', "-.-."}, {'D', "-.."}, {'E', "."},
            {'F', "..-."}, {'G', "--."}, {'H', "...."}, {'I', ".."}, {'J', ".---"},
            {'K', "-.-"}, {'L', ".-.."}, {'M', "--"}, {'N', "-."}, {'O', "---"},
            {'P', ".--."}, {'Q', "--.-"}, {'R', ".-."}, {'S', "..."}, {'T', "-"},
            {'U', "..-"}, {'V', "...-"}, {'W', ".--"}, {'X', "-..-"}, {'Y', "-.--"},
            {'Z', "--.."}, {'1', ".----"}, {'2', "..---"}, {'3', "...--"}, {'4', "....-"},
            {'5', "....."}, {'6', "-...."}, {'7', "--..."}, {'8', "---.."}, {'9', "----."},
            {'0', "-----"}, {' ', "/"}
        };

        public static readonly Dictionary<string, char> MorseToText =
            TextToMorse.ToDictionary(pair => pair.Value, pair => pair.Key);
    }
}

namespace Task3And4.Services
{
    using Task3And4.Dictionary;

    public class MorseTranslatorService
    {
        public string Encode(string input)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in input.ToUpper())
            {
                if (MorseCodeMap.TextToMorse.TryGetValue(c, out string? code))
                    sb.Append(code + " ");
            }
            return sb.ToString().Trim();
        }

        public string Decode(string morseInput)
        {
            StringBuilder sb = new StringBuilder();
            string[] tokens = morseInput.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                if (MorseCodeMap.MorseToText.TryGetValue(token, out char symbol))
                    sb.Append(symbol);
                else
                    sb.Append('?');
            }
            return sb.ToString();
        }
    }
}

namespace Task3And4.Runner
{
    using Task3And4.Services;

    public static class MorseRunner
    {
        public static void Run()
        {
            MorseTranslatorService translator = new MorseTranslatorService();

            Console.WriteLine("Завдання 3");
            Console.Write("Введіть текст латиницею: ");
            string text = Console.ReadLine() ?? "";
            string encoded = translator.Encode(text);
            Console.WriteLine($"Морзе: {encoded}\n");

            Console.WriteLine("Завдання 4");
            Console.Write("Введіть код Морзе (символи через пробіл, слова через '/'): ");
            string morse = Console.ReadLine() ?? "";
            string decoded = translator.Decode(morse);
            Console.WriteLine($"Текст: {decoded}");
        }
    }
}

namespace Task5.Library
{
    namespace Books
    {
        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public string Genre { get; set; }
            public bool IsAvailable { get; set; } = true;

            public Book(string title, string author, string genre)
            {
                Title = title;
                Author = author;
                Genre = genre;
            }

            public override string ToString() =>
                $"\"{Title}\" — {Author} [{Genre}] ({(IsAvailable ? "Доступна" : "Видана")})";
        }
    }

    namespace Members
    {
        public class Member
        {
            public string FullName { get; set; }
            public int TicketNumber { get; set; }
            public List<Books.Book> BorrowedBooks { get; } = new List<Books.Book>();

            public Member(string fullName, int ticketNumber)
            {
                FullName = fullName;
                TicketNumber = ticketNumber;
            }
        }
    }

    namespace Operations
    {
        namespace Management
        {
            public class LibraryService
            {
                private readonly List<Books.Book> _catalog = new List<Books.Book>();
                private readonly List<Members.Member> _members = new List<Members.Member>();

                public void AddBook(Books.Book book) => _catalog.Add(book);
                public void RegisterMember(Members.Member member) => _members.Add(member);

                public void BorrowBook(int ticketNumber, string bookTitle)
                {
                    var member = _members.Find(m => m.TicketNumber == ticketNumber);
                    var book = _catalog.Find(b => b.Title.Equals(bookTitle, StringComparison.OrdinalIgnoreCase));

                    if (member == null || book == null || !book.IsAvailable)
                    {
                        Console.WriteLine($"Не вдалося видати \"{bookTitle}\".");
                        return;
                    }

                    book.IsAvailable = false;
                    member.BorrowedBooks.Add(book);
                    Console.WriteLine($"Видано \"{book.Title}\" читачеві {member.FullName}.");
                }

                public void ReturnBook(int ticketNumber, string bookTitle)
                {
                    var member = _members.Find(m => m.TicketNumber == ticketNumber);
                    var book = member?.BorrowedBooks.Find(b => b.Title.Equals(bookTitle, StringComparison.OrdinalIgnoreCase));

                    if (member == null || book == null)
                    {
                        Console.WriteLine($"Не вдалося повернути \"{bookTitle}\".");
                        return;
                    }

                    book.IsAvailable = true;
                    member.BorrowedBooks.Remove(book);
                    Console.WriteLine($"Повернуто \"{book.Title}\" від {member.FullName}.");
                }

                public void PrintCatalog()
                {
                    Console.WriteLine("Каталог:");
                    foreach (var book in _catalog)
                        Console.WriteLine("  " + book);
                }
            }
        }
    }

    public static class LibraryRunner
    {
        public static void Run()
        {
            Console.WriteLine("Завдання 5");
            var service = new Operations.Management.LibraryService();

            service.AddBook(new Books.Book("Кобзар", "Тарас Шевченко", "Поезія"));
            service.AddBook(new Books.Book("Місто", "Валер'ян Підмогильний", "Роман"));
            service.RegisterMember(new Members.Member("Ірина Мельник", 205));

            service.PrintCatalog();
            service.BorrowBook(205, "Кобзар");
            service.PrintCatalog();
            service.ReturnBook(205, "Кобзар");
            service.PrintCatalog();
        }
    }
}

namespace Task6.TodoApp
{
    public enum TaskStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Deferred
    }

    public class TaskItem
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public TaskStatus Status { get; private set; }

        public TaskItem(string title, string description, TaskStatus status = TaskStatus.NotStarted)
        {
            Title = title;
            Description = description;
            Status = status;
        }

        public void ChangeStatus(TaskStatus newStatus) => Status = newStatus;

        public override string ToString() => $"[{Status}] {Title} — {Description}";
    }

    public class TaskManager
    {
        private readonly List<TaskItem> _tasks = new List<TaskItem>();

        public void AddTask(TaskItem task) => _tasks.Add(task);

        public void PrintByStatus(TaskStatus status)
        {
            Console.WriteLine($"Статус {status}:");
            var items = _tasks.Where(t => t.Status == status).ToList();
            if (items.Count == 0)
            {
                Console.WriteLine("  (немає завдань)");
                return;
            }
            foreach (var item in items)
                Console.WriteLine("  " + item);
        }
    }

    public static class TodoRunner
    {
        public static void Run()
        {
            Console.WriteLine("Завдання 6");
            var manager = new TaskManager();

            var t1 = new TaskItem("Створити проєкт", "Ініціалізувати консольний додаток");
            var t2 = new TaskItem("Написати тести", "Перевірити граничні випадки", TaskStatus.InProgress);
            var t3 = new TaskItem("Оновити документацію", "Додати опис класів", TaskStatus.Deferred);

            manager.AddTask(t1);
            manager.AddTask(t2);
            manager.AddTask(t3);

            manager.PrintByStatus(TaskStatus.NotStarted);
            manager.PrintByStatus(TaskStatus.InProgress);

            t1.ChangeStatus(TaskStatus.Completed);
            t2.ChangeStatus(TaskStatus.Completed);

            manager.PrintByStatus(TaskStatus.Completed);
        }
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Task1And2.Runner.TicTacToeRunner.Run();
        Console.WriteLine("\n----------------------------------------\n");

        Task3And4.Runner.MorseRunner.Run();
        Console.WriteLine("\n----------------------------------------\n");

        Task5.Library.LibraryRunner.Run();
        Console.WriteLine("\n----------------------------------------\n");

        Task6.TodoApp.TodoRunner.Run();
    }
}