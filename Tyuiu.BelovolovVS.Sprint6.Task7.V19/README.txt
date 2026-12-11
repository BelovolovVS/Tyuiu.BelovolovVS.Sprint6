Task7, вариант 19 — Avalonia для macOS

Структура повторяет твой Task6: три проекта .Lib, .Test и Avalonia-приложение.

ВАЖНО ПРО DLL ТИУ:
В корне твоего репозитория уже лежит tyuiu.cources.programming.interfaces.dll.
Распакуй папки проектов из архива прямо в корень существующего репозитория Sprint6,
рядом с папками Task6. Тогда HintPath в Lib.csproj найдёт DLL через ..\.
Не удаляй и не перемещай существующую DLL.

Открой проекты в Rider и выполни восстановление NuGet.
Запуск приложения: Tyuiu.BelovolovVS.Sprint6.Task7.V19.
Запуск теста: dotnet test Tyuiu.BelovolovVS.Sprint6.Task7.V19.Test.

CSV-файлы используют разделитель ';'. Для проверки в архив добавлен пример
InPutFileTask7V19_SAMPLE.csv. Это тестовые данные, а не оригинальный файл преподавателя.
