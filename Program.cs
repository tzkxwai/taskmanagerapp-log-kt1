using System.Diagnostics;
using System.Text;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var logsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "logs");
Directory.CreateDirectory(logsDirectory);

var appLogger = new AppLogger(Path.Combine(logsDirectory, "app.log"));
var traceSource = new TraceSource("TaskManagerTrace", SourceLevels.Verbose);
var traceListener = new TextWriterTraceListener(Path.Combine(logsDirectory, "trace.log"))
{
    TraceOutputOptions = TraceOptions.DateTime
};
traceSource.Listeners.Clear();
traceSource.Listeners.Add(traceListener);
traceSource.Switch.Level = SourceLevels.Verbose;

var taskManager = new TaskManager(appLogger, traceSource);

appLogger.Info("Программа TaskManager запущена.");
Console.WriteLine("TaskManager запущен.");
Console.WriteLine("Команды: add, remove, list, exit");

while (true)
{
    Console.Write("\nВведите команду: ");
    var command = Console.ReadLine()?.Trim().ToLowerInvariant();

    switch (command)
    {
        case "add":
            Console.Write("Введите название задачи: ");
            var titleToAdd = Console.ReadLine();
            taskManager.AddTask(titleToAdd);
            break;

        case "remove":
            Console.Write("Введите название задачи для удаления: ");
            var titleToRemove = Console.ReadLine();
            taskManager.RemoveTask(titleToRemove);
            break;

        case "list":
            taskManager.ListTasks();
            break;

        case "exit":
            appLogger.Info("Завершение работы программы.");
            traceSource.TraceEvent(TraceEventType.Information, 0, "Остановка цикла команд.");
            traceSource.Flush();
            return;

        default:
            Console.WriteLine("Неизвестная команда. Доступно: add, remove, list, exit");
            appLogger.Warning($"Введена неизвестная команда: '{command ?? "<null>"}'.");
            break;
    }
}

sealed class TaskManager(AppLogger logger, TraceSource traceSource)
{
    private readonly List<string> _tasks = [];

    public void AddTask(string? taskTitle)
    {
        traceSource.TraceEvent(TraceEventType.Verbose, 0, "[TRACE] Начало операции AddTask.");

        if (string.IsNullOrWhiteSpace(taskTitle))
        {
            logger.Error("Нельзя добавить пустую задачу.");
            traceSource.TraceEvent(TraceEventType.Warning, 0, "Попытка добавить пустую задачу.");
            traceSource.TraceEvent(TraceEventType.Verbose, 0, "[TRACE] Конец операции AddTask.");
            traceSource.Flush();
            return;
        }

        _tasks.Add(taskTitle.Trim());
        logger.Info($"Задача \"{taskTitle.Trim()}\" успешно добавлена.");

        traceSource.TraceEvent(TraceEventType.Verbose, 0, "[TRACE] Конец операции AddTask.");
        traceSource.Flush();
    }

    public void RemoveTask(string? taskTitle)
    {
        traceSource.TraceEvent(TraceEventType.Verbose, 0, "[TRACE] Начало операции RemoveTask.");

        if (string.IsNullOrWhiteSpace(taskTitle))
        {
            logger.Error("Нельзя удалить задачу с пустым названием.");
            traceSource.TraceEvent(TraceEventType.Warning, 0, "Попытка удалить задачу с пустым названием.");
            traceSource.TraceEvent(TraceEventType.Verbose, 0, "[TRACE] Конец операции RemoveTask.");
            traceSource.Flush();
            return;
        }

        var normalizedTitle = taskTitle.Trim();
        var removed = _tasks.Remove(normalizedTitle);

        if (removed)
        {
            logger.Info($"Задача \"{normalizedTitle}\" удалена.");
        }
        else
        {
            logger.Error($"Задача \"{normalizedTitle}\" не найдена.");
        }

        traceSource.TraceEvent(TraceEventType.Verbose, 0, "[TRACE] Конец операции RemoveTask.");
        traceSource.Flush();
    }

    public void ListTasks()
    {
        logger.Info($"Всего задач: {_tasks.Count}.");

        if (_tasks.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        Console.WriteLine("Список задач:");
        for (var i = 0; i < _tasks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_tasks[i]}");
        }
    }
}

sealed class AppLogger(string filePath)
{
    private readonly object _sync = new();

    public void Info(string message) => Write("INFO", message);
    public void Warning(string message) => Write("WARN", message);
    public void Error(string message) => Write("ERROR", message);

    private void Write(string level, string message)
    {
        var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
        Console.WriteLine(line);

        lock (_sync)
        {
            File.AppendAllText(filePath, line + Environment.NewLine, Encoding.UTF8);
        }
    }
}
