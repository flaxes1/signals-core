# signals-core

## Связанные репозитории

https://github.com/flaxes1/signals-generator-app

Клонируйте `signals-core` и `signals-generator-app` в один родительский каталог.
Приложение ссылается на `..\signals-core\SignalProcessing.Core\SignalProcessing.Core.csproj`.
Библиотека собирается независимо от приложения. Нужны Visual Studio с компонентом .NET Desktop Development, .NET Framework 4.8 Developer Pack и .NET SDK.

## Происхождение

Основа — предоставленный проект SignalParser прошлого семестра. Задания 3.1–3.3 реализуются сейчас; даты коммитов отражают оформление изменений.

## Проверка путей (3.1, Д.4)

При переименовании каталога `signals-core` решение приложения не находит проект библиотеки: Visual Studio показывает недоступный проект и отсутствующий файл проекта. Верните имя каталога или согласованно исправьте относительные пути в .sln и ProjectReference.

## Состав библиотеки

| Класс | Назначение | Ошибки |
|---|---|---|
| SingleChannelSignal | Отсчёты и частота, Гц | ArgumentNullException: нет массива; ArgumentOutOfRangeException: частота не положительна или не конечна |
| SingleChannelSignalReader | Частота в первой строке, далее отсчёты | InvalidDataException с номером строки; ошибки файловой системы |
| SingleChannelSignalWriter | Запись чисел с точкой и round-trip точностью | ArgumentNullException: нет сигнала; ArgumentException: неконечные отсчёты; ошибки файловой системы |
| OfflineFilter | Симметричное среднее с повторением крайних отсчётов | Null-массив или неположительное/чётное окно |
| OnlineFilter | Потоковое среднее, Reset перед новым сигналом | Null-массив или неположительное окно |
| CircularBuffer&lt;T&gt; | Последние Capacity элементов, O(1) добавление | Неположительная ёмкость или индекс вне Count |
| SignalOperations | Sum с дополнением нулями, Concat | Null-список/элемент, пустой список, различающиеся частоты |
| Resampler | Линейная интерполяция без выхода за длительность | Нет сигнала, некорректная новая частота, чрезмерный размер |
| SingleChannelRangeAnalyzer | Непрерывные фрагменты вне диапазона | Сохранён API исходного проекта |
| OutOfRangeEventArgs | Индексы начала и конца фрагмента | Сохранён API исходного проекта |

## Запуск тестов

Откройте SignalProcessing.Core.sln в Visual Studio. Восстановите NuGet-пакеты xunit 2.9.3, xunit.runner.visualstudio 2.8.2 и Microsoft.NET.Test.Sdk 17.11.1. Выберите Test → Test Explorer → Run All Tests.

Из Developer PowerShell: `dotnet test SignalProcessing.Core.sln -m:1`.
Основные проекты и тесты рассчитаны на .NET Framework 4.8 (Windows). Проверки охватывают обязательные пункты 1–40, включая домашнее задание. Дополнительный медианный фильтр (пункт Д.4) не включён.

## Генерация (3.3)

Создайте SineParameters, LineParameters, NoiseParameters, SquareParameters, TriangleParameters или ExponentialParameters, передайте объект в SignalGeneratorFactory.Create, затем вызовите Generate с SamplingParameters. Частота задаётся в Гц, длительность и фазовый сдвиг — в секундах. Неположительные периоды/постоянные времени, отрицательный размах и неконечные параметры отвергаются ArgumentOutOfRangeException. Null дискретизации/DTO — ArgumentNullException, неизвестный тип DTO — NotSupportedException.

SamplingParameters округляет frequency × duration до ближайшего целого; очень короткий сигнал может содержать ноль отсчётов. TimeAt проверяет индекс. Подробности и ручная проверка: REPORT-3.3.md.
