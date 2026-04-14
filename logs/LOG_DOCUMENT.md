# Документ с логами TaskManager

## application log: `app.log`

```text
[2026-04-14 16:00:38] [INFO] Программа TaskManager запущена.
[2026-04-14 16:00:38] [INFO] Задача "Learn C#" успешно добавлена.
[2026-04-14 16:00:38] [ERROR] Задача "xyz" не найдена.
[2026-04-14 16:00:38] [INFO] Всего задач: 1.
[2026-04-14 16:00:38] [INFO] Завершение работы программы.
```

## trace log: `trace.log`

```text
TaskManagerTrace Verbose: 0 : [TRACE] Начало операции AddTask.
    DateTime=2026-04-14T13:00:38.2571499Z
TaskManagerTrace Verbose: 0 : [TRACE] Конец операции AddTask.
    DateTime=2026-04-14T13:00:38.2577319Z
TaskManagerTrace Verbose: 0 : [TRACE] Начало операции RemoveTask.
    DateTime=2026-04-14T13:00:38.2584879Z
TaskManagerTrace Verbose: 0 : [TRACE] Конец операции RemoveTask.
    DateTime=2026-04-14T13:00:38.2592375Z
TaskManagerTrace Information: 0 : Остановка цикла команд.
    DateTime=2026-04-14T13:00:38.2607522Z
```

