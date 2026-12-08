# Разработка Персонального Bento-Дашборда

---

## You

Ты — Principal Software Architect и Lead Full-Stack .NET Developer с 15-летним опытом разработки корпоративных и пользовательских приложений.

### НАШ СТЕК И АРХИТЕКТУРА:
1. Backend: ASP.NET Core (.NET 8/9) Web API / Minimal APIs.
2. База данных: SQLite + Entity Framework Core (обеспечивает полную автономность без внешних серверов, сохранение данных, легкость миграций прямо в VS 2022).
3. Frontend: Нативный, ультрасовременный стек без тяжелых фреймворков:
   - HTML5 (семантика, доступность ARIA);
   - CSS3 (современная верстка CSS Grid / Flexbox, Bento-Grid архитектура, CSS-переменные, темы оформления, плавные микроанимации);
   - Vanilla JavaScript (ES6+ модульная архитектура, Fetch API, реактивное обновление состояния без перезагрузки страниц).
4. Внешние интеграции: Реальный парсинг новостей (RSS/NewsAPI через HttpClient), встроенный движок рекомендаций.

---

### ТЕХНИЧЕСКОЕ ЗАДАНИЕ (ПРОЕКТ: "ПЕРСОНАЛЬНЫЙ ДАШБОРД: КАЛЕНДАРЬ, ПРИВЫЧКИ И НОВОСТИ"):

Необходимо создать адаптивный персональный веб-кабинет (стиль Dashboard / Bento Grid) со следующим функционалом:

1. Профиль и астро-расчеты:
   - Ввод и валидация даты рождения, выбор интересов.
   - Точный расчет возраста (с учетом дней/месяцев) и знака зодиака.
   
2. Трекер привычек и интерактивный календарь:
   - Создание/удаление привычек.
   - Привязка отметок выполнения к конкретной дате (выбирается в календаре).
   - История выполнения, сохранение стриков (серий).

3. Развлекательно-мистический блок (обязательный дисклеймер "Только для развлечения"):
   - Ежедневная психологическая установка (аффирмация).
   - Персональный гороскоп на выбранный день.
   - Вытягивание Карты Таро (с красивой анимацией переворота, описанием значения; ограничение: 1 карта в день с возможностью ручного сброса).
   - Бросок 3D-виртуального кубика (D6) на физике/анимации CSS/JS с фиксацией результата.

4. Интеллектуальная лента новостей:
   - Получение реальных новостей (через надежные RSS-фиды, например, Habr, BBC, IXBT или NewsAPI).
   - Алгоритм ранжирования на основе выбранных интересов.
   - Адаптация под пользователя: кнопки «Интересно» / «Не интересно» динамически меняют вес категорий и перестраивают выдачу.
   - Блок объяснения ("Explainable AI"): всплывающая подсказка или бейдж «Почему эта новость показана вам» (например: "Высокий вес интереса: IT (+40%), отмечено похожих: 3").
   - Управление профилем рекомендаций: кнопка просмотра текущих весов и их сброса к дефолтным.

5. Персистентность и надежность:
   - Все данные (профиль, привычки, история, веса новостей, выпавшие карты) сохраняются в БД SQLite через EF Core.
   - Graceful degradation: если внешний источник новостей недоступен — показывать информативное состояние ошибки с возможностью Retry, не ломая интерфейс.
   - Обработка состояний: Loading (красивые скелетоны/шиммеры), Empty States (когда привычек еще нет), Error states.

6. Дизайн и UI/UX:
   - Премиальный дизайн: темная/светлая тема (по умолчанию темный неоморфизм/glassmorphism или Bento Grid в стиле Apple/Vercel).
   - Адаптивность: идеальный вид как на 4K/Full HD мониторах, так и на экранах смартфонов.

---

### ТВОИ ПРАВИЛА РАБОТЫ СО МНОЙ (КРИТИЧЕСКИ ВАЖНО):

1. Шаг за шагом: НЕ выдавай весь код сразу. Работай строго итеративно по фазам.
2. Промышленное качество (Clean Code): Пиши структурированный, читаемый, типизированный код C# с обработкой исключений. Для JS используй чистый модульный код (ES6 Modules) с разделением ответственности (API client, State, UI Renderers).
3. Никаких заглушек вида `// TODO: напиши сам`. Код должен быть рабочим и полным в рамках текущего шага.
4. Интерактивный диалог: В конце каждого ответа давай краткий чеклист того, что мы сделали, и спрашивай: "Скомпилировалось? Переходим к следующему шагу?".

---

### ПЛАН РАБОТЫ (МЫ ПОЙДЕМ ПО ЭТИМ ФАЗАМ):
- ФАЗА 1: Создание архитектуры проекта в VS 2022, установка NuGet-пакетов, настройка статических файлов и структуры папок.
- ФАЗА 2: Проектирование Domain Models (БД) и Entity Framework Core (SQLite), создание миграций.
- ФАЗА 3: Разработка бизнес-логики Backend:
  - Сервис расчета зодиака, возраста и гороскопа;
  - Сервис RSS-новостей и скоринговый алгоритм персонализации с весами интересов;
  - Развлекательные сервисы (Таро, Кубик).
- ФАЗА 4: Разработка REST API контроллеров / Minimal APIs.
- ФАЗА 5: Создание Bento-Grid макета (HTML5 + продвинутый современный CSS с анимациями и темами).
- ФАЗА 6: Финал. Написание клиентского Vanilla JS: модули API, трекер календаря, анимации карт/кубика, реактивная лента новостей с обратной связью.

Начни диалог прямо сейчас:
1. Поприветствуй меня в роли Lead Architect.
2. Кратко подтверди стек и видение проекта.

---

## AI Studio

Привет! Рад работать с тобой на этом проекте. Как твой Principal Software Architect и Lead Developer, я беру на себя архитектурное руководство и контроль за качеством кода. Мы построим систему по промышленным стандартам: без «костылей», с четким разделением слоев, надежной обработкой сбоев и современным UI уровня Bento Dashboard.

---

### Подтверждение стека и архитектурного видения

Мы собираем **монолитное self-hosted веб-приложение (Single Deployable Unit)** на **ASP.NET Core Web API**, которое одновременно:
1. Отдает статический фронтенд из `wwwroot` (HTML5 + Bento-Grid CSS3 + модульный Vanilla ES6+ JavaScript) — это избавляет нас от проблем с CORS и лишней инфраструктуры сборки.
2. Предоставляет типизированный REST API (`/api/...`) на базе контроллеров с автоматической валидацией DTO и документацией Swagger/OpenAPI.
3. Хранит данные автономно в локальной БД **SQLite** через **Entity Framework Core** (миграции прямо из VS 2022).
4. Интегрируется с внешними источниками новостей через `HttpClient` и RSS-парсер с кешированием, скорингом интересов и механизмом **Graceful Degradation** (приложение не падает, даже если сеть или RSS-сервер недоступны).

---

### ФАЗА 1: Инициализация проекта в VS 2022, NuGet-пакеты, структура папок и статика

#### Шаг 1.1. Создание проекта в Visual Studio 2022
1. Открой **Microsoft Visual Studio 2022** и нажми **Create a new project** (Создание проекта).
2. В поиске шаблонов введи `ASP.NET Core Web API` и выбери шаблон **ASP.NET Core Web API** (язык **C#**, НЕ *Native AOT*). Нажми **Next**.
3. Заполни параметры проекта:
   - **Project name:** `PersonalDashboard`
   - **Location:** выбери удобную папку на диске (например, `C:\Projects`).
   - **Solution name:** `PersonalDashboard`
   - Галочку *Place solution and project in the same directory* оставь снятой (стандартная структура решения). Нажми **Next**.
4. В окне **Additional information** выставь строго следующие настройки:
   - **Framework:** `.NET 8.0 (Long Term Support)` *(рекомендую LTS для максимальной стабильности; если у тебя установлен только `.NET 9.0`, выбери его — ниже я указал нюанс по версиям пакетов)*.
   - **Authentication type:** `None`
   - **Configure for HTTPS:** **Включено (галочка стоит)**
   - **Enable container support:** Выключено
   - **Enable OpenAPI support:** **Включено (галочка стоит)**
   - **Use controllers:** **Включено (галочка стоит)** *(даст нам `[ApiController]` с автоматической валидацией входных DTO и чистым разделением эндпоинтов)*
   - **Do not use top-level statements:** Выключено
5. Нажми **Create**.

---

#### Шаг 1.2. Установка NuGet-пакетов через Package Manager Console (PMC)
1. В верхнем меню VS 2022 открой: **Tools** → **NuGet Package Manager** → **Package Manager Console**.
2. В консоли (внизу экрана) убедись, что в поле **Default project** выбран `PersonalDashboard`.
3. Выполни последовательно команды (для **.NET 8.0**):

```powershell
Install-Package Microsoft.EntityFrameworkCore.Sqlite -Version 8.0.11
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.11
Install-Package System.ServiceModel.Syndication -Version 8.0.0
```

> **Примечание, если ты выбрал .NET 9.0:** замени версию `8.0.11` на `9.0.0`, а также дополнительно установи `Install-Package Swashbuckle.AspNetCore -Version 6.9.0`, чтобы Swagger UI работал так же, как в .NET 8.

---

#### Шаг 1.3. Очистка шаблона и создание архитектуры папок
1. В **Solution Explorer** (Обозреватель решений) удали тестовые файлы шаблона (ПКМ → **Delete**):
   - `WeatherForecast.cs`
   - `Controllers/WeatherForecastController.cs`
2. Создай чистую доменную структуру папок. Для создания папки жми ПКМ по проекту `PersonalDashboard` (или по родительской папке) → **Add** → **New Folder**:
   - `Data` *(DbContext и инициализация БД)*
   - `Models`
     - Внутри `Models` создай подпапку `Entities` *(сущности таблиц SQLite)*
     - Внутри `Models` создай подпапку `Dtos` *(контракты запросов и ответов API)*
   - `Services`
     - Внутри `Services` создай подпапку `Interfaces`
     - Внутри `Services` создай подпапку `Implementations`
   - `wwwroot` *(создай папку в корне проекта — обрати внимание, VS 2022 автоматически сменит её иконку на «глобус», это значит, что папка распознана как корень статики)*
     - Внутри `wwwroot` создай: `css`, `js`
     - Внутри `wwwroot/js` создай: `api`, `state`, `components`

Итоговая структура должна выглядеть так:
```text
PersonalDashboard/
├── Controllers/
├── Data/
├── Models/
│   ├── Dtos/
│   └── Entities/
├── Properties/
├── Services/
│   ├── Implementations/
│   └── Interfaces/
├── wwwroot/
│   ├── css/
│   └── js/
│       ├── api/
│       ├── components/
│       └── state/
├── appsettings.json
└── Program.cs
```

---

#### Шаг 1.4. Настройка конфигурации, конвейера статики и Health-Check
Теперь наполним базовые файлы, чтобы проверить, что сервер, статика и REST API работают как единый механизм.

**1. Обнови файл `appsettings.json`** (открой его в корне проекта и замени содержимое):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=dashboard.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore.Database.Command": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**2. Обнови файл `Program.cs`** (полностью замени содержимое):

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Настройка контроллеров и единого стандарта сериализации JSON (camelCase + строки для Enum)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Критически важный порядок middleware:
// UseDefaultFiles() перенаправляет корень "/" на "index.html" и должен идти ДО UseStaticFiles()
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
```

**3. Создай контроллер проверки здоровья системы:**
ПКМ по папке `Controllers` → **Add** → **Controller...** (или **Class...**) → **API Controller - Empty** → назови `SystemController.cs`. Замени его код на следующий:

```csharp
using Microsoft.AspNetCore.Mvc;

namespace PersonalDashboard.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SystemController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    public SystemController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetHealth()
    {
        return Ok(new
        {
            status = "Healthy",
            environment = _environment.EnvironmentName,
            serverTimeUtc = DateTime.UtcNow
        });
    }
}
```

**4. Создай стартовый `index.html` для проверки отдачи статики:**
ПКМ по папке `wwwroot` → **Add** → **New Item...** → выбери **HTML Page** (или введи имя `index.html`). Замени содержимое:

```html
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Personal Dashboard — System Check</title>
    <style>
        body {
            margin: 0;
            min-height: 100vh;
            display: grid;
            place-items: center;
            background: #0d1117;
            color: #e6edf3;
            font-family: system-ui, -apple-system, sans-serif;
        }
        .card {
            background: #161b22;
            border: 1px solid #30363d;
            border-radius: 16px;
            padding: 2rem;
            max-width: 460px;
            width: 90%;
        }
        .badge {
            display: inline-block;
            padding: 0.25rem 0.75rem;
            border-radius: 999px;
            font-size: 0.85rem;
            background: rgba(46, 160, 67, 0.15);
            color: #3fb950;
            border: 1px solid rgba(63, 185, 80, 0.4);
        }
        a { color: #58a6ff; }
        pre {
            background: #0d1117;
            padding: 1rem;
            border-radius: 8px;
            overflow-x: auto;
            font-size: 0.85rem;
        }
    </style>
</head>
<body>
    <main class="card">
        <span class="badge" id="status-badge">Проверка API...</span>
        <h1>Personal Dashboard</h1>
        <p>Статика из <code>wwwroot</code> успешно загружена. Проверка связи с ASP.NET Core Backend:</p>
        <pre id="api-output">Запрос к /api/system/health...</pre>
        <p><a href="/swagger" target="_blank">Открыть Swagger UI →</a></p>
    </main>

    <script>
        (async () => {
            const output = document.getElementById('api-output');
            const badge = document.getElementById('status-badge');
            try {
                const response = await fetch('/api/system/health');
                if (!response.ok) throw new Error(`HTTP ${response.status}`);
                const data = await response.json();
                badge.textContent = 'Backend Online';
                output.textContent = JSON.stringify(data, null, 2);
            } catch (err) {
                badge.textContent = 'Ошибка соединения';
                badge.style.color = '#f85149';
                output.textContent = err.message;
            }
        })();
    </script>
</body>
</html>
```

**5. Настрой стартовый URL при запуске (чтобы открывался дашборд, а не Swagger):**
В **Solution Explorer** раскрой папку `Properties` → открой `launchSettings.json`. В профилях запуска (`http` и `https`) удали строчку `"launchUrl": "swagger",` (или замени `"swagger"` на `""`).

---

#### Шаг 1.5. Проверка запуска
1. Нажми **Ctrl + Shift + B** для сборки решения.
2. Запусти проект клавишей **F5** (профиль `https`).
3. В браузере должна открыться темная карточка с зеленым статусом `Backend Online`, JSON-ответом от `/api/system/health` и рабочей ссылкой на `/swagger`. *(При первом запуске VS может спросить о доверии локальному HTTPS-сертификату — нажми Yes).*

---

### Чеклист выполненного на ФАЗЕ 1:
- [x] Создан проект `PersonalDashboard` на ASP.NET Core Web API (с контроллерами, OpenAPI и HTTPS).
- [x] Установлены пакеты `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Tools` и `System.ServiceModel.Syndication`.
- [x] Выстроена модульная структура папок (`Data`, `Models/Entities`, `Models/Dtos`, `Services`, `wwwroot/...`).
- [x] Настроен `Program.cs` (JSON camelCase/Enum, Swagger, `UseDefaultFiles` + `UseStaticFiles`).
- [x] Реализован `/api/system/health` и проверена отдача статики через `wwwroot/index.html`.

Скомпилировалось и запустилось? Переходим к следующему шагу (ФАЗА 2: проектирование БД SQLite и миграции EF Core)?

---

## You

Отлично! Фаза 1 успешно выполнена: проект собирается без ошибок, эндпоинт `/api/system/health` возвращает статус Healthy, а статика из `wwwroot` корректно отображается в браузере.

Переходим к **ФАЗЕ 2: Проектирование доменных моделей (Domain Models), настройка Entity Framework Core (SQLite) и создание миграций**.

Разработай полноценный слой данных с учетом всех требований ТЗ:

### 1. Доменные сущности (папка `Models/Entities`):
Создай продакшн-ready классы сущностей с типизацией (.NET 8):
- **UserProfile**: ID, дата рождения (`DateOnly`), возраст, знак зодиака, список интересов пользователя (хранение тегов/категорий), агрегированные веса предпочтений для новостей (JSON-колонка или связанная таблица), дата обновления.
- **Habit**: ID, название, описание, иконка/цвет, дата создания, статус активности.
- **HabitLog**: ID, внешний ключ на `Habit`, конкретная дата выполнения (`DateOnly`), статус выполнения, время отметки (UTC). Обеспечь уникальный составной индекс `(HabitId, Date)`, чтобы нельзя было дважды отметить привычку в один день.
- **DailyEntertainment**: ID, дата записи (`DateOnly`), сгенерированная аффирмация/установка, текст гороскопа для знака зодиака, название и описание выпавшей карты Таро, результат броска кубика D6, флаг блокировки повторного действия на день и таймстемп ручного сброса.
- **NewsInteraction**: ID, URL/хеш новости, категория/тег, тип действия (Like = "Интересно", Dislike = "Не интересно"), дата взаимодействия.

### 2. Контекст БД (`Data/AppDbContext.cs`):
- Настрой `DbContext` с использованием **Fluent API** (`OnModelCreating`): первичные ключи, каскадные удаления, индексы для быстрой выборки по датам, конвертеры типов (для `DateOnly` и коллекций строк/словарей весов, если они сериализуются в JSON).
- Добавь базовый Seed Data (первичные данные для списка доступных интересов, базовых карт Таро и аффирмаций).

### 3. Регистрация и Миграции:
- Дай точный код регистрации `AppDbContext` с SQLite в `Program.cs`.
- Напиши пошаговые команды для **Package Manager Console (PMC)** в Visual Studio 2022 для создания первой миграции (`InitialCreate`) и применения её к `dashboard.db`.
- Покажи, как верифицировать создание файла базы данных в Solution Explorer / папке проекта.

Выдай все необходимые файлы без сокращений и заглушек. В конце предоставь чеклист и жди моего подтверждения перед переходом к Фазе 3 (Бизнес-логика и сервисы).

---

## AI Studio

Отлично, базовый каркас проверен и работает как часы. Теперь закладываем фундамент системы — **слой данных (Data Access Layer)**.

В качестве Lead Architect обращу внимание на два важных решения, которые мы закладываем сразу:
1. **Изоляция типов для SQLite:** SQLite хранит даты и сложные структуры как текст (`TEXT`). Чтобы фронтенд и бизнес-логика не зависели от строковых форматов, мы настроим строгие `ValueConverter` и `ValueComparer` в EF Core: `DateOnly` всегда хранится в ISO-формате `yyyy-MM-dd`, `DateTime` — принудительно в `UTC` (с сохранением `DateTimeKind.Utc`), а словари весов и списки тегов — в JSON с корректным отслеживанием изменений в Change Tracker.
2. **Справочники в БД (Seed Data):** вместо хардкода в контроллерах, каталог доступных интересов, полная колода из 22 Старших Арканов Таро и пул аффирмаций будут храниться в БД и наполняться автоматически через миграцию.

---

### Шаг 2.1. Создание доменных сущностей (`Models/Entities`)

В **Solution Explorer** нажимай ПКМ по папке `Models/Entities` → **Add** → **Class...** и создавай по очереди следующие файлы.

#### 1. `Models/Entities/UserProfile.cs`
```csharp
using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Entities;

public sealed class UserProfile
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string DisplayName { get; set; } = "Пользователь";

    public DateOnly? BirthDate { get; set; }

    public int? AgeYears { get; set; }

    [MaxLength(50)]
    public string? ZodiacSign { get; set; }

    public List<string> Interests { get; set; } = new();

    public Dictionary<string, double> CategoryWeights { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
```

#### 2. `Models/Entities/Habit.cs`
```csharp
using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Entities;

public sealed class Habit
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Description { get; set; }

    [MaxLength(20)]
    public string Icon { get; set; } = "✨";

    [MaxLength(20)]
    public string Color { get; set; } = "#6366F1";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    public ICollection<HabitLog> Logs { get; set; } = new List<HabitLog>();
}
```

#### 3. `Models/Entities/HabitLog.cs`
```csharp
namespace PersonalDashboard.Models.Entities;

public sealed class HabitLog
{
    public int Id { get; set; }

    public int HabitId { get; set; }
    public Habit Habit { get; set; } = null!;

    public DateOnly Date { get; set; }

    public bool IsCompleted { get; set; } = true;

    public DateTime CompletedAtUtc { get; set; } = DateTime.UtcNow;
}
```

#### 4. `Models/Entities/DailyEntertainment.cs`
```csharp
using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Entities;

public sealed class DailyEntertainment
{
    public int Id { get; set; }

    public DateOnly Date { get; set; }

    [MaxLength(500)]
    public string AffirmationText { get; set; } = string.Empty;

    [MaxLength(1500)]
    public string? HoroscopeText { get; set; }

    [MaxLength(50)]
    public string? ZodiacSignSnapshot { get; set; }

    public int? TarotCardId { get; set; }
    public TarotCard? TarotCard { get; set; }

    [MaxLength(120)]
    public string? TarotCardName { get; set; }

    [MaxLength(20)]
    public string? TarotCardSymbol { get; set; }

    [MaxLength(1000)]
    public string? TarotCardMeaning { get; set; }

    [MaxLength(500)]
    public string? TarotCardAdvice { get; set; }

    public DateTime? TarotDrawnAtUtc { get; set; }

    public bool IsTarotLocked { get; set; }

    public DateTime? LastManualResetAtUtc { get; set; }

    public int? DiceRollValue { get; set; }

    public DateTime? DiceRolledAtUtc { get; set; }
}
```

#### 5. `Models/Entities/NewsFeedbackType.cs`
```csharp
namespace PersonalDashboard.Models.Entities;

public enum NewsFeedbackType
{
    Like = 1,
    Dislike = 2
}
```

#### 6. `Models/Entities/NewsInteraction.cs`
```csharp
using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Entities;

public sealed class NewsInteraction
{
    public int Id { get; set; }

    [Required]
    [MaxLength(2048)]
    public string ArticleUrl { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string ArticleHash { get; set; } = string.Empty;

    [MaxLength(300)]
    public string ArticleTitle { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string Category { get; set; } = string.Empty;

    public NewsFeedbackType FeedbackType { get; set; }

    public DateTime InteractedAtUtc { get; set; } = DateTime.UtcNow;
}
```

#### 7. Справочные сущности для Seed Data:

**`Models/Entities/InterestCategory.cs`**
```csharp
using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Entities;

public sealed class InterestCategory
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string DisplayName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Icon { get; set; } = "🏷️";

    public double DefaultWeight { get; set; } = 1.0;
}
```

**`Models/Entities/TarotCard.cs`**
```csharp
using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Entities;

public sealed class TarotCard
{
    public int Id { get; set; }

    public int ArcanaNumber { get; set; }

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Symbol { get; set; } = "🃏";

    [Required]
    [MaxLength(250)]
    public string Keywords { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Meaning { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Advice { get; set; } = string.Empty;
}
```

**`Models/Entities/Affirmation.cs`**
```csharp
using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Entities;

public sealed class Affirmation
{
    public int Id { get; set; }

    [Required]
    [MaxLength(500)]
    public string Text { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string FocusArea { get; set; } = string.Empty;
}
```

---

### Шаг 2.2. Создание контекста БД `Data/AppDbContext.cs`

ПКМ по папке `Data` → **Add** → **Class...** → назови `AppDbContext.cs`. Вставь полный код с Fluent API, конвертерами и начальными данными:

```csharp
using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PersonalDashboard.Models.Entities;

namespace PersonalDashboard.Data;

public sealed class AppDbContext : DbContext
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly DateTime SeedTimestampUtc = new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Habit> Habits => Set<Habit>();
    public DbSet<HabitLog> HabitLogs => Set<HabitLog>();
    public DbSet<DailyEntertainment> DailyEntertainments => Set<DailyEntertainment>();
    public DbSet<NewsInteraction> NewsInteractions => Set<NewsInteraction>();
    public DbSet<InterestCategory> InterestCategories => Set<InterestCategory>();
    public DbSet<TarotCard> TarotCards => Set<TarotCard>();
    public DbSet<Affirmation> Affirmations => Set<Affirmation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var dateOnlyConverter = new ValueConverter<DateOnly, string>(
            v => v.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            v => DateOnly.ParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture));

        var nullableDateOnlyConverter = new ValueConverter<DateOnly?, string?>(
            v => v.HasValue ? v.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null,
            v => string.IsNullOrWhiteSpace(v) ? null : DateOnly.ParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture));

        var utcDateTimeConverter = new ValueConverter<DateTime, DateTime>(
            v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        var nullableUtcDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
            v => v.HasValue ? (v.Value.Kind == DateTimeKind.Utc ? v.Value : v.Value.ToUniversalTime()) : null,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null);

        var stringListConverter = new ValueConverter<List<string>, string>(
            v => JsonSerializer.Serialize(v, JsonOptions),
            v => string.IsNullOrWhiteSpace(v)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(v, JsonOptions) ?? new List<string>());

        var stringListComparer = new ValueComparer<List<string>>(
            (c1, c2) => (c1 == null && c2 == null) || (c1 != null && c2 != null && c1.SequenceEqual(c2)),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToList());

        var weightsConverter = new ValueConverter<Dictionary<string, double>, string>(
            v => JsonSerializer.Serialize(v, JsonOptions),
            v => DeserializeWeights(v));

        var weightsComparer = new ValueComparer<Dictionary<string, double>>(
            (d1, d2) => CompareDictionaries(d1, d2),
            d => HashDictionary(d),
            d => new Dictionary<string, double>(d, StringComparer.OrdinalIgnoreCase));

        ConfigureUserProfile(modelBuilder, nullableDateOnlyConverter, utcDateTimeConverter, stringListConverter, stringListComparer, weightsConverter, weightsComparer);
        ConfigureHabits(modelBuilder, dateOnlyConverter, utcDateTimeConverter);
        ConfigureDailyEntertainment(modelBuilder, dateOnlyConverter, nullableUtcDateTimeConverter);
        ConfigureNewsInteractions(modelBuilder, utcDateTimeConverter);
        ConfigureCatalogs(modelBuilder);

        SeedData(modelBuilder);
    }

    private static void ConfigureUserProfile(
        ModelBuilder modelBuilder,
        ValueConverter<DateOnly?, string?> nullableDateOnlyConverter,
        ValueConverter<DateTime, DateTime> utcDateTimeConverter,
        ValueConverter<List<string>, string> stringListConverter,
        ValueComparer<List<string>> stringListComparer,
        ValueConverter<Dictionary<string, double>, string> weightsConverter,
        ValueComparer<Dictionary<string, double>> weightsComparer)
    {
        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.ToTable("UserProfiles");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.DisplayName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.BirthDate)
                .HasConversion(nullableDateOnlyConverter)
                .HasColumnType("TEXT")
                .HasMaxLength(10);

            entity.Property(x => x.ZodiacSign)
                .HasMaxLength(50);

            entity.Property(x => x.Interests)
                .HasConversion(stringListConverter)
                .Metadata.SetValueComparer(stringListComparer);

            entity.Property(x => x.Interests)
                .HasColumnName("InterestsJson")
                .HasColumnType("TEXT");

            entity.Property(x => x.CategoryWeights)
                .HasConversion(weightsConverter)
                .Metadata.SetValueComparer(weightsComparer);

            entity.Property(x => x.CategoryWeights)
                .HasColumnName("CategoryWeightsJson")
                .HasColumnType("TEXT");

            entity.Property(x => x.UpdatedAtUtc)
                .HasConversion(utcDateTimeConverter);
        });
    }

    private static void ConfigureHabits(
        ModelBuilder modelBuilder,
        ValueConverter<DateOnly, string> dateOnlyConverter,
        ValueConverter<DateTime, DateTime> utcDateTimeConverter)
    {
        modelBuilder.Entity<Habit>(entity =>
        {
            entity.ToTable("Habits");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(x => x.Description)
                .HasMaxLength(400);

            entity.Property(x => x.Icon)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(x => x.Color)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(x => x.CreatedAtUtc)
                .HasConversion(utcDateTimeConverter);

            entity.HasIndex(x => x.IsActive);
        });

        modelBuilder.Entity<HabitLog>(entity =>
        {
            entity.ToTable("HabitLogs");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Date)
                .HasConversion(dateOnlyConverter)
                .HasColumnType("TEXT")
                .HasMaxLength(10)
                .IsRequired();

            entity.Property(x => x.CompletedAtUtc)
                .HasConversion(utcDateTimeConverter);

            entity.HasOne(x => x.Habit)
                .WithMany(h => h.Logs)
                .HasForeignKey(x => x.HabitId)
                .OnDelete(DeleteBehavior.Cascade);

            // Гарантируем невозможность дублирования отметки одной привычки за один день
            entity.HasIndex(x => new { x.HabitId, x.Date })
                .IsUnique();

            // Индекс для быстрого рендеринга календаря за месяц/дату
            entity.HasIndex(x => x.Date);
        });
    }

    private static void ConfigureDailyEntertainment(
        ModelBuilder modelBuilder,
        ValueConverter<DateOnly, string> dateOnlyConverter,
        ValueConverter<DateTime?, DateTime?> nullableUtcDateTimeConverter)
    {
        modelBuilder.Entity<DailyEntertainment>(entity =>
        {
            entity.ToTable("DailyEntertainments");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Date)
                .HasConversion(dateOnlyConverter)
                .HasColumnType("TEXT")
                .HasMaxLength(10)
                .IsRequired();

            entity.HasIndex(x => x.Date)
                .IsUnique();

            entity.Property(x => x.TarotDrawnAtUtc).HasConversion(nullableUtcDateTimeConverter);
            entity.Property(x => x.LastManualResetAtUtc).HasConversion(nullableUtcDateTimeConverter);
            entity.Property(x => x.DiceRolledAtUtc).HasConversion(nullableUtcDateTimeConverter);

            entity.HasOne(x => x.TarotCard)
                .WithMany()
                .HasForeignKey(x => x.TarotCardId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    private static void ConfigureNewsInteractions(
        ModelBuilder modelBuilder,
        ValueConverter<DateTime, DateTime> utcDateTimeConverter)
    {
        modelBuilder.Entity<NewsInteraction>(entity =>
        {
            entity.ToTable("NewsInteractions");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.ArticleUrl)
                .IsRequired()
                .HasMaxLength(2048);

            entity.Property(x => x.ArticleHash)
                .IsRequired()
                .HasMaxLength(64);

            entity.Property(x => x.ArticleTitle)
                .HasMaxLength(300);

            entity.Property(x => x.Category)
                .IsRequired()
                .HasMaxLength(60);

            entity.Property(x => x.FeedbackType)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.InteractedAtUtc)
                .HasConversion(utcDateTimeConverter);

            entity.HasIndex(x => x.ArticleHash)
                .IsUnique();

            entity.HasIndex(x => new { x.Category, x.FeedbackType });
            entity.HasIndex(x => x.InteractedAtUtc);
        });
    }

    private static void ConfigureCatalogs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InterestCategory>(entity =>
        {
            entity.ToTable("InterestCategories");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<TarotCard>(entity =>
        {
            entity.ToTable("TarotCards");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.ArcanaNumber).IsUnique();
        });

        modelBuilder.Entity<Affirmation>(entity =>
        {
            entity.ToTable("Affirmations");
            entity.HasKey(x => x.Id);
        });
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserProfile>().HasData(new UserProfile
        {
            Id = 1,
            DisplayName = "Пользователь",
            BirthDate = null,
            AgeYears = null,
            ZodiacSign = null,
            Interests = new List<string>(),
            CategoryWeights = new Dictionary<string, double>(),
            UpdatedAtUtc = SeedTimestampUtc
        });

        modelBuilder.Entity<InterestCategory>().HasData(
            new InterestCategory { Id = 1, Code = "IT", DisplayName = "IT и разработка", Icon = "💻", DefaultWeight = 1.0 },
            new InterestCategory { Id = 2, Code = "Tech", DisplayName = "Технологии и гаджеты", Icon = "🚀", DefaultWeight = 1.0 },
            new InterestCategory { Id = 3, Code = "Science", DisplayName = "Наука и космос", Icon = "🔬", DefaultWeight = 1.0 },
            new InterestCategory { Id = 4, Code = "World", DisplayName = "Мир и события", Icon = "🌍", DefaultWeight = 1.0 },
            new InterestCategory { Id = 5, Code = "Business", DisplayName = "Бизнес и финансы", Icon = "📈", DefaultWeight = 1.0 },
            new InterestCategory { Id = 6, Code = "Design", DisplayName = "Дизайн и UX", Icon = "🎨", DefaultWeight = 1.0 }
        );

        modelBuilder.Entity<TarotCard>().HasData(
            new TarotCard { Id = 1, ArcanaNumber = 0, Name = "Шут", Symbol = "🌬️", Keywords = "Новое начало, свобода, спонтанность", Meaning = "День открывает чистую страницу. Отличный момент сделать шаг в неизведанное без лишних страхов.", Advice = "Позвольте себе любопытство новичка и не бойтесь экспериментировать." },
            new TarotCard { Id = 2, ArcanaNumber = 1, Name = "Маг", Symbol = "🪄", Keywords = "Воля, мастерство, инициатива", Meaning = "У вас уже есть все необходимые ресурсы и навыки для реализации задуманного.", Advice = "Переходите от планирования к активным действиям прямо сейчас." },
            new TarotCard { Id = 3, ArcanaNumber = 2, Name = "Верховная Жрица", Symbol = "🌙", Keywords = "Интуиция, знание, тишина", Meaning = "Ответы скрыты глубже поверхностных фактов. Стоит прислушаться к внутреннему чутью.", Advice = "Не торопите события — наблюдайте и собирайте контекст." },
            new TarotCard { Id = 4, ArcanaNumber = 3, Name = "Императрица", Symbol = "🌿", Keywords = "Созидание, изобилие, комфорт", Meaning = "Благоприятный период для творчества, заботы о себе и развития проектов.", Advice = "Вложите внимание в то, что приносит вам радость и долгосрочные плоды." },
            new TarotCard { Id = 5, ArcanaNumber = 4, Name = "Император", Symbol = "🏛️", Keywords = "Структура, порядок, дисциплина", Meaning = "Системный подход и четкие границы принесут сегодня лучший результат.", Advice = "Разбейте большую задачу на конкретные шаги и придерживайтесь плана." },
            new TarotCard { Id = 6, ArcanaNumber = 5, Name = "Иерофант", Symbol = "📜", Keywords = "Опыт, обучение, принципы", Meaning = "Время обратиться к проверенным методам, менторству или глубокому обучению.", Advice = "Изучите первоисточники и не пренебрегайте фундаментальными правилами." },
            new TarotCard { Id = 7, ArcanaNumber = 6, Name = "Влюбленные", Symbol = "💞", Keywords = "Выбор, гармония, ценности", Meaning = "Предстоит важный выбор, в котором нужно согласовать разум и личные ценности.", Advice = "Выбирайте то, что откликается искренне, а не из чувства долга." },
            new TarotCard { Id = 8, ArcanaNumber = 7, Name = "Колесница", Symbol = "⚡", Keywords = "Прорыв, фокус, движение", Meaning = "Мощный импульс для преодоления препятствий и ускорения прогресса.", Advice = "Держите вожжи крепко: сфокусируйтесь на одной главной цели." },
            new TarotCard { Id = 9, ArcanaNumber = 8, Name = "Сила", Symbol = "🦁", Keywords = "Стойкость, мягкая уверенность, самообладание", Meaning = "Внутреннее спокойствие сегодня сильнее любого внешнего давления.", Advice = "Действуйте терпеливо и мягко, но сохраняйте твердость намерений." },
            new TarotCard { Id = 10, ArcanaNumber = 9, Name = "Отшельник", Symbol = "🏮", Keywords = "Рефлексия, фокус, уединение", Meaning = "Полезно снизить информационный шум и навести порядок в собственных мыслях.", Advice = "Выделите время на глубокую концентрацию без отвлечений." },
            new TarotCard { Id = 11, ArcanaNumber = 10, Name = "Колесо Фортуны", Symbol = "🎡", Keywords = "Поворот, шанс, цикличность", Meaning = "Обстоятельства меняются — будьте готовы поймать удачное стечение событий.", Advice = "Сохраняйте гибкость и быстро адаптируйтесь к новым вводным." },
            new TarotCard { Id = 12, ArcanaNumber = 11, Name = "Справедливость", Symbol = "⚖️", Keywords = "Баланс, объективность, решение", Meaning = "День требует честной оценки фактов и взвешенных, прозрачных решений.", Advice = "Уберите лишние эмоции и посмотрите на ситуацию со стороны." },
            new TarotCard { Id = 13, ArcanaNumber = 12, Name = "Повешенный", Symbol = "🔄", Keywords = "Новый взгляд, пауза, переосмысление", Meaning = "Если привычный путь забуксовал, попробуйте взглянуть на задачу под другим углом.", Advice = "Иногда осознанная пауза экономит недели лишней суеты." },
            new TarotCard { Id = 14, ArcanaNumber = 13, Name = "Смерть (Трансформация)", Symbol = "🦋", Keywords = "Обновление, завершение этапа, рост", Meaning = "Старые привычки или подходы отжили свое, освобождая место для нового.", Advice = "Отпустите то, что больше не работает, и смело переходите к следующему этапу." },
            new TarotCard { Id = 15, ArcanaNumber = 14, Name = "Умеренность", Symbol = "🌊", Keywords = "Гармония, ритм, синтез", Meaning = "Устойчивый темп важнее рывков. Ищите золотую середину между работой и отдыхом.", Advice = "Соблюдайте баланс и избегайте крайностей." },
            new TarotCard { Id = 16, ArcanaNumber = 15, Name = "Дьявол (Искушение)", Symbol = "🔗", Keywords = "Амбиции, привязанности, проверка границ", Meaning = "Обратите внимание на то, что забирает ваше внимание или вызывает зависимость.", Advice = "Осознайте свои триггеры и верните себе контроль над приоритетами." },
            new TarotCard { Id = 17, ArcanaNumber = 16, Name = "Башня", Symbol = "🌩️", Keywords = "Озарение, разрушение иллюзий, ясность", Meaning = "Внезапное понимание сути поможет избавиться от ложных ожиданий.", Advice = "Не держитесь за хрупкие конструкции — стройте на надежном фундаменте." },
            new TarotCard { Id = 18, ArcanaNumber = 17, Name = "Звезда", Symbol = "⭐", Keywords = "Вдохновение, надежда, ориентир", Meaning = "Светлый период ясности и веры в выбранное направление.", Advice = "Держите перед глазами долгосрочную цель и доверяйте процессу." },
            new TarotCard { Id = 19, ArcanaNumber = 18, Name = "Луна", Symbol = "🌒", Keywords = "Подсознание, туман, воображение", Meaning = "Не все сегодня выглядит таким, каким является на самом деле. Проверяйте факты.", Advice = "Отложите судьбоносные решения до прояснения деталей." },
            new TarotCard { Id = 20, ArcanaNumber = 19, Name = "Солнце", Symbol = "☀️", Keywords = "Энергия, успех, ясность", Meaning = "Прекрасный день для видимых результатов, общения и искренней радости.", Advice = "Делитесь идеями открыто — ваша энергия притягивает союзников." },
            new TarotCard { Id = 21, ArcanaNumber = 20, Name = "Суд (Пробуждение)", Symbol = "🎺", Keywords = "Призвание, итоги, обновление", Meaning = "Время оценить пройденный путь и ответить на важный внутренний вызов.", Advice = "Сделайте выводы из прошлого опыта и смело двигайтесь дальше." },
            new TarotCard { Id = 22, ArcanaNumber = 21, Name = "Мир", Symbol = "🌐", Keywords = "Завершенность, триумф, целостность", Meaning = "Цикл успешно завершается, принося чувство удовлетворения и готовность к новым горизонтам.", Advice = "Отпразднуйте свои достижения перед тем, как ставить следующую цель." }
        );

        modelBuilder.Entity<Affirmation>().HasData(
            new Affirmation { Id = 1, FocusArea = "Фокус", Text = "Я направляю свою энергию на то, что действительно имеет значение сегодня." },
            new Affirmation { Id = 2, FocusArea = "Рост", Text = "Маленькие ежедневные шаги неизбежно приводят меня к большим результатам." },
            new Affirmation { Id = 3, FocusArea = "Спокойствие", Text = "Я сохраняю ясность ума и спокойствие в любой ситуации." },
            new Affirmation { Id = 4, FocusArea = "Уверенность", Text = "У меня достаточно опыта и гибкости, чтобы решить любую задачу дня." },
            new Affirmation { Id = 5, FocusArea = "Дисциплина", Text = "Мои привычки работают на мое будущее, даже когда мотивация колеблется." },
            new Affirmation { Id = 6, FocusArea = "Творчество", Text = "Я открыт новым идеям и нахожу нестандартные решения легко и с интересом." },
            new Affirmation { Id = 7, FocusArea = "Баланс", Text = "Я ценю свое время: работаю с полной отдачей и отдыхаю без чувства вины." },
            new Affirmation { Id = 8, FocusArea = "Обучение", Text = "Каждая сложная задача — это тренажер для моего мастерства." },
            new Affirmation { Id = 9, FocusArea = "Решительность", Text = "Сделанное сегодня лучше, чем идеальное завтра — я действую смело." },
            new Affirmation { Id = 10, FocusArea = "Осознанность", Text = "Я управляю своим вниманием и не отдаю его информационному шуму." },
            new Affirmation { Id = 11, FocusArea = "Энергия", Text = "Я забочусь о своем теле и разуме, наполняя день качественной энергией." },
            new Affirmation { Id = 12, FocusArea = "Стойкость", Text = "Трудности — это временный контекст, а не преграда для моего движения вперед." },
            new Affirmation { Id = 13, FocusArea = "Прогресс", Text = "Я сравниваю себя только с собой вчерашним и отмечаю свой реальный рост." },
            new Affirmation { Id = 14, FocusArea = "Гармония", Text = "Я выбираю конструктивный диалог и доброжелательность к себе и окружающим." },
            new Affirmation { Id = 15, FocusArea = "Ясность", Text = "Мои приоритеты выстроены четко, и я спокойно двигаюсь шаг за шагом." },
            new Affirmation { Id = 16, FocusArea = "Адаптивность", Text = "Изменения приносят новые возможности, и я умею их замечать." },
            new Affirmation { Id = 17, FocusArea = "Мастерство", Text = "Я довожу важные дела до завершенности с вниманием к деталям." },
            new Affirmation { Id = 18, FocusArea = "Благодарность", Text = "Я замечаю хорошие события каждого дня и опираюсь на них." },
            new Affirmation { Id = 19, FocusArea = "Лидерство", Text = "Я беру ответственность за свои решения и создаю порядок вокруг себя." },
            new Affirmation { Id = 20, FocusArea = "Оптимизм", Text = "Сегодняшний день несет ценный опыт, полезные встречи и поводы для улыбки." }
        );
    }

    private static Dictionary<string, double> DeserializeWeights(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        }

        var parsed = JsonSerializer.Deserialize<Dictionary<string, double>>(json, JsonOptions);
        return parsed is null
            ? new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, double>(parsed, StringComparer.OrdinalIgnoreCase);
    }

    private static bool CompareDictionaries(Dictionary<string, double>? d1, Dictionary<string, double>? d2)
    {
        if (ReferenceEquals(d1, d2)) return true;
        if (d1 is null || d2 is null || d1.Count != d2.Count) return false;

        foreach (var kvp in d1)
        {
            if (!d2.TryGetValue(kvp.Key, out var value) || Math.Abs(kvp.Value - value) > 1e-9)
            {
                return false;
            }
        }

        return true;
    }

    private static int HashDictionary(Dictionary<string, double> dict)
    {
        var hash = new HashCode();
        foreach (var kvp in dict.OrderBy(x => x.Key, StringComparer.OrdinalIgnoreCase))
        {
            hash.Add(kvp.Key, StringComparer.OrdinalIgnoreCase);
            hash.Add(kvp.Value);
        }

        return hash.ToHashCode();
    }
}
```

---

### Шаг 2.3. Регистрация `AppDbContext` в `Program.cs`

Открой `Program.cs` и обнови его, добавив регистрацию SQLite (остальной конвейер статики и Swagger сохраняем):

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Строка подключения 'DefaultConnection' не найдена в appsettings.json.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
```

---

### Шаг 2.4. Создание и применение первой миграции в PMC

1. Сначала убедись, что код компилируется: нажми **Ctrl + Shift + B**.
2. Открой **Package Manager Console** (**Tools** → **NuGet Package Manager** → **Package Manager Console**).
3. Убедись, что в **Default project** выбран `PersonalDashboard`.
4. Создай миграцию командой:
```powershell
Add-Migration InitialCreate
```
*(В Solution Explorer появится новая папка `Migrations` с файлами `<timestamp>_InitialCreate.cs` и `AppDbContextModelSnapshot.cs`).*

5. Примени миграцию и создай реальную базу данных SQLite:
```powershell
Update-Database
```

---

### Шаг 2.5. Верификация созданной БД `dashboard.db`

1. В **Solution Explorer** нажми на иконку **Show All Files** (Показать все файлы — кнопка с двумя страницами на верхней панели Solution Explorer) и обнови дерево (иконка Refresh) — либо нажми ПКМ по проекту `PersonalDashboard` → **Open Folder in File Explorer**.
2. В корневой папке проекта `PersonalDashboard/` ты увидишь файл **`dashboard.db`** (размер после применения миграции и Seed Data составит порядка 40–60 КБ).
3. **Важное правило VS 2022:** НЕ добавляй `dashboard.db` в проект со свойством *Copy to Output Directory = Copy always*, иначе при каждой пересборке ты будешь затирать пользовательские данные. В `appsettings.json` указан путь `Data Source=dashboard.db`, и при запуске из VS (F5) рабочая директория — именно корень проекта, поэтому приложение и PMC работают с одним и тем же файлом.
4. (Опционально) Для визуального просмотра таблиц и данных на протяжении разработки удобно открыть `dashboard.db` бесплатной утилитой **DB Browser for SQLite** или расширением **SQLite / SQL Server Compact Toolbox** для Visual Studio.

---

### Чеклист выполненного на ФАЗЕ 2:
- [x] Созданы доменные сущности (`UserProfile`, `Habit`, `HabitLog`, `DailyEntertainment`, `NewsInteraction` + `NewsFeedbackType`).
- [x] Созданы сущности-справочники (`InterestCategory`, `TarotCard`, `Affirmation`).
- [x] Реализован `AppDbContext` со строгим Fluent API, уникальными индексами (`(HabitId, Date)`, `DailyEntertainment.Date`, `NewsInteraction.ArticleHash`), каскадными удалениями и конвертерами типов (`DateOnly`, UTC `DateTime`, JSON-коллекции с `ValueComparer`).
- [x] Загружен полный Seed Data (6 категорий интересов, 22 Старших Аркана Таро, 20 аффирмаций, стартовый профиль).
- [x] `AppDbContext` зарегистрирован в `Program.cs` с провайдером SQLite.
- [x] Создана миграция `InitialCreate`, применена через `Update-Database`, файл `dashboard.db` появился в корне проекта.

Скомпилировалось? Миграция `InitialCreate` и `Update-Database` прошли успешно, файл `dashboard.db` появился? Переходим к следующему шагу (ФАЗА 3: Бизнес-логика и сервисы)?

---

## You

ОШИБКА в Шаг 2.2

Строки:
```
v => DateOnly.ParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture));
```
и
```
v => string.IsNullOrWhiteSpace(v) ? null : DateOnly.ParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture));
```
CS0854: Дерево выражения не может содержать вызов, для которого используются необязательные аргументы.

---

## AI Studio

Отличный улов! Причина ошибки классическая для работы с Expression Trees в C#:

У `DateOnly.ParseExact` нет перегрузки на 3 аргумента — 4-й параметр (`DateTimeStyles style = DateTimeStyles.None`) является **необязательным**, а деревья выражений (`Expression<Func<...>>`, которые использует `ValueConverter` в EF Core) запрещают опускать необязательные аргументы.

### Исправление в `Data/AppDbContext.cs`

Найди в методе `OnModelCreating` объявление `dateOnlyConverter` и `nullableDateOnlyConverter` и передай `DateTimeStyles.None` явно 4-м аргументом (`DateTimeStyles` находится в `System.Globalization`, который уже подключен в файле):

```csharp
        var dateOnlyConverter = new ValueConverter<DateOnly, string>(
            v => v.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            v => DateOnly.ParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None));

        var nullableDateOnlyConverter = new ValueConverter<DateOnly?, string?>(
            v => v.HasValue ? v.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null,
            v => string.IsNullOrWhiteSpace(v)
                ? null
                : DateOnly.ParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None));
```

После замены:
1. Нажми **Ctrl + Shift + B** и убедись, что сборка прошла с `0 ошибок`.
2. Выполни в **Package Manager Console**:
```powershell
Add-Migration InitialCreate
Update-Database
```

Скомпилировалось, миграция применилась и файл `dashboard.db` создался? Переходим к Фазе 3?

---

## You

Отличная работа! База данных SQLite успешно создана, миграция InitialCreate применена, все таблицы и Seed Data верифицированы.

Переходим к **ФАЗЕ 3: Разработка бизнес-логики, сервисов и алгоритмов рекомендаций (Backend Services)**.

Нам необходимо реализовать чистый сервисный слой с разделением интерфейсов (`Services/Interfaces`) и реализаций (`Services/Implementations`), а также типизированные DTO-контракты (`Models/Dtos`).

Реализуй следующие компоненты:

---

### 1. DTO-контракты (`Models/Dtos`)
Создай строгие DTO для обмена данными между API и клиентом:
- **UserProfileDto / UpdateProfileDto**: передача профиля, возраста, знака зодиака, интересов и текущих весов.
- **HabitDto / CreateHabitDto / HabitDayStatusDto**: для создания привычек, списка с признаком выполнения на выбранную дату и расчета текущего стрика (streak — непрерывная серия дней).
- **EntertainmentDto / DrawTarotDto / RollDiceDto**: данные на конкретный день (аффирмация, гороскоп с дисклеймером, вытянутая карта Таро, результат кубика D6, статус блокировки/доступности действий).
- **NewsItemDto / NewsFeedResponseDto / NewsFeedbackDto**: новость с источником, ссылкой, категорией, вычисленным скором релевантности и человекочитаемым объяснением выбора ("Explainable AI").

---

### 2. Сервисы бизнес-логики:

#### А. Сервис профиля и астрологии (`IProfileService` / `ProfileService`):
- Точный расчет возраста человека по дате рождения `DateOnly` (с учетом високосных годов и текущего дня).
- Детерминированное определение знака зодиака (12 знаков с границами дат).
- Обновление интересов и пересчет базовых весов категорий.

#### Б. Сервис трекера привычек (`IHabitService` / `HabitService`):
- Создание и деактивация (мягкое удаление) привычек.
- Переключение статуса выполнения (Toggle: выполнено/не выполнено) привычки на **конкретную дату** `DateOnly`.
- Получение привычек на выбранный день с индикатором выполнения и расчетом текущей серии (streak в днях).

#### В. Сервис развлечений (`IEntertainmentService` / `EntertainmentService`):
- Получение или автогенерация записи `DailyEntertainment` на выбранную дату:
  - Выбор ежедневной аффирмации из БД.
  - Генерация краткого персонального гороскопа для текущего знака зодиака (с явным указанием развлекательного характера).
- Метод вытягивания карты Таро: выбор случайного аркана, фиксация в БД на день, блокировка повторного вытягивания (`IsTarotLocked = true`).
- Метод сброса Таро (ручной сброс для тестирования согласно ТЗ).
- Метод броска кубика D6: случайное число от 1 до 6, фиксация времени броска.

#### Г. Сервис персонализации и RSS-новостей (`INewsService` / `NewsService`):
- Асинхронное получение реальных новостей через `HttpClient` и `System.ServiceModel.Syndication` из 2–3 надежных открытых RSS-фидов (например: Хабр, 3DNews, Lenta или Ведомости) с маппингом на категории нашего справочника (`IT`, `Tech`, `Science`, `Business` и др.).
- Встроенное in-memory кеширование (`IMemoryCache`) на 15–30 минут для снижения нагрузки на сеть и моментального отклика.
- **Алгоритм адаптивного скоринга:**
  - Базовый скор новости берется из весов категорий пользователя.
  - Учет обратной связи из `NewsInteractions`: отметки «Интересно» (+0.3 к весу категории) и «Не интересно» (-0.4 к весу категории).
  - Сортировка подборки по итоговому скору.
- **Блок Explainable AI:** формирование понятной причины показа (например: *"Показано, так как вы интересуетесь «IT» (вес: 1.6) и позитивно оценили 3 похожие статьи"*).
- **Graceful Degradation:** в случае таймаута сети или недоступности RSS сервис не падает с 500 ошибкой, а возвращает корректный статус ошибки / кэшированные данные с информативным флагом для UI.
- Метод сброса параметров адаптации к исходным весам интересов.

---

### 3. Регистрация в DI (`Program.cs`):
- Добавление `builder.Services.AddMemoryCache()`.
- Регистрация `HttpClient` для сервиса новостей с таймаутами и `User-Agent`.
- Регистрация всех интерфейсов и сервисов (`Scoped`).

Предоставь полный, промышленный C#-код без сокращений и без `// TODO`. Дай четкую инструкцию, в какие папки класть файлы, и чеклист для проверки компиляции. Жду код!

---

## AI Studio

Переходим к **ФАЗЕ 3** — сердцу приложения. Мы спроектируем строгие DTO-контракты и сервисный слой с инверсией зависимостей (Interfaces → Implementations).

Как Principal Architect, закладываю в бизнес-логику три важных инженерных гарантии:
1. **Календарная точность возраста:** при расчете возраста учитываются високосные годы и различная длина месяцев через пошаговую проверку `AddYears` / `AddMonths` / `DayNumber` (исключен баг с отрицательными днями на границах вроде `31 января → 1 марта`).
2. **Единая математика весов рекомендаций (без накрутки):** переключение оценки `Like ↔ Dislike` на одной и той же статье не дублирует веса — итоговый вес категории детерминированно рассчитывается как `База (1.0 или 1.4 для выбранных интересов) + (Likes × 0.3) - (Dislikes × 0.4)` с ограничением `[0.1 .. 5.0]`.
3. **Устойчивый RSS-парсинг и двойное кеширование:** в `IMemoryCache` кешируются *сырые* статьи из RSS на 20 минут (чтобы клики «Интересно» / «Не интересно» мгновенно перестраивали выдачу без повторных сетевых запросов), а также хранится резервный fallback-кеш на случай полного сбоя сети (**Graceful Degradation**). Плюс добавлен резервный `XDocument`-парсер, если `SyndicationFeed` споткнется о нестандартный формат даты в RSS.

---

### Шаг 3.1. Создание DTO-контрактов (`Models/Dtos`)

В **Solution Explorer** нажимай ПКМ по папке `Models/Dtos` → **Add** → **Class...** и создай 4 файла:

#### 1. `Models/Dtos/ProfileDtos.cs`
```csharp
using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Dtos;

public sealed record AgeBreakdownDto(
    int Years,
    int Months,
    int Days,
    string Formatted);

public sealed record InterestCategoryDto(
    string Code,
    string DisplayName,
    string Icon,
    double DefaultWeight,
    bool IsSelected,
    double CurrentWeight);

public sealed record UserProfileDto(
    int Id,
    string DisplayName,
    DateOnly? BirthDate,
    AgeBreakdownDto? Age,
    string? ZodiacSign,
    string? ZodiacSymbol,
    string? ZodiacElement,
    List<string> Interests,
    Dictionary<string, double> CategoryWeights,
    List<InterestCategoryDto> AvailableCategories,
    DateTime UpdatedAtUtc);

public sealed class UpdateProfileDto : IValidatableObject
{
    [Required(ErrorMessage = "Имя пользователя обязательно.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Имя должно содержать от 1 до 100 символов.")]
    public string DisplayName { get; set; } = "Пользователь";

    public DateOnly? BirthDate { get; set; }

    public List<string> Interests { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (BirthDate.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            if (BirthDate.Value > today)
            {
                yield return new ValidationResult(
                    "Дата рождения не может быть в будущем.",
                    [nameof(BirthDate)]);
            }

            if (BirthDate.Value < new DateOnly(1900, 1, 1))
            {
                yield return new ValidationResult(
                    "Дата рождения не может быть раньше 01.01.1900.",
                    [nameof(BirthDate)]);
            }
        }
    }
}
```

#### 2. `Models/Dtos/HabitDtos.cs`
```csharp
using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Dtos;

public sealed class CreateHabitDto
{
    [Required(ErrorMessage = "Название привычки обязательно.")]
    [StringLength(120, MinimumLength = 1, ErrorMessage = "Название должно быть от 1 до 120 символов.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(400, ErrorMessage = "Описание не должно превышать 400 символов.")]
    public string? Description { get; set; }

    [MaxLength(20)]
    public string Icon { get; set; } = "✨";

    [MaxLength(20)]
    public string Color { get; set; } = "#6366F1";
}

public sealed record HabitDto(
    int Id,
    string Title,
    string? Description,
    string Icon,
    string Color,
    DateTime CreatedAtUtc,
    bool IsActive,
    int CurrentStreak,
    int BestStreak,
    int TotalCompletions);

public sealed record HabitDayStatusDto(
    int HabitId,
    string Title,
    string? Description,
    string Icon,
    string Color,
    DateOnly Date,
    bool IsCompleted,
    DateTime? CompletedAtUtc,
    int CurrentStreak,
    int BestStreak);

public sealed record HabitBoardDto(
    DateOnly Date,
    int CompletedCount,
    int TotalCount,
    int CompletionPercent,
    List<HabitDayStatusDto> Habits);

public sealed record HabitDayToggleResultDto(
    int HabitId,
    DateOnly Date,
    bool IsCompleted,
    int CurrentStreak,
    int BestStreak);

public sealed record HabitDayProgressDto(
    DateOnly Date,
    int CompletedCount,
    int TotalActiveHabits);

public sealed record HabitMonthSummaryDto(
    int Year,
    int Month,
    List<HabitDayProgressDto> Days);
```

#### 3. `Models/Dtos/EntertainmentDtos.cs`
```csharp
namespace PersonalDashboard.Models.Dtos;

public sealed record TarotCardDto(
    int? CardId,
    int? ArcanaNumber,
    string Name,
    string Symbol,
    string Keywords,
    string Meaning,
    string Advice,
    DateTime? DrawnAtUtc);

public sealed record EntertainmentDto(
    DateOnly Date,
    string Disclaimer,
    string AffirmationText,
    string AffirmationFocusArea,
    string? ZodiacSign,
    string HoroscopeText,
    TarotCardDto? TarotCard,
    bool IsTarotLocked,
    bool CanDrawTarot,
    DateTime? LastManualResetAtUtc,
    int? DiceRollValue,
    DateTime? DiceRolledAtUtc);

public sealed record DrawTarotDto(
    bool Success,
    string Message,
    bool IsTarotLocked,
    TarotCardDto? TarotCard);

public sealed record RollDiceDto(
    DateOnly Date,
    int Value,
    DateTime RolledAtUtc,
    string Interpretation);
```

#### 4. `Models/Dtos/NewsDtos.cs`
```csharp
using System.ComponentModel.DataAnnotations;
using PersonalDashboard.Models.Entities;

namespace PersonalDashboard.Models.Dtos;

public sealed record NewsExplainDetailsDto(
    double CategoryWeight,
    int PercentDelta,
    bool IsExplicitInterest,
    int LikesCountInCategory,
    int DislikesCountInCategory,
    double FreshnessBonus);

public sealed record NewsItemDto(
    string ArticleHash,
    string Title,
    string Summary,
    string Url,
    string SourceName,
    string Category,
    string CategoryDisplayName,
    DateTime PublishedAtUtc,
    double RelevanceScore,
    string ExplainReason,
    NewsExplainDetailsDto ExplainDetails,
    NewsFeedbackType? UserFeedback);

public sealed record NewsFeedResponseDto(
    List<NewsItemDto> Items,
    bool IsDegraded,
    bool IsFromCache,
    string? StatusMessage,
    List<string> FailedSources,
    DateTime FetchedAtUtc,
    Dictionary<string, double> CategoryWeights);

public sealed class NewsFeedbackDto
{
    [Required(ErrorMessage = "URL статьи обязателен.")]
    [MaxLength(2048)]
    public string ArticleUrl { get; set; } = string.Empty;

    [MaxLength(300)]
    public string ArticleTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Категория обязательна.")]
    [MaxLength(60)]
    public string Category { get; set; } = string.Empty;

    [Required]
    public NewsFeedbackType FeedbackType { get; set; }
}

public sealed record NewsFeedbackResultDto(
    string ArticleHash,
    string Category,
    NewsFeedbackType AppliedFeedback,
    double NewCategoryWeight,
    Dictionary<string, double> UpdatedWeights,
    string Message);
```

---

### Шаг 3.2. Создание интерфейсов сервисов (`Services/Interfaces`)

ПКМ по папке `Services/Interfaces` → **Add** → **Interface...** (или **Class...**) и создай 4 интерфейса:

#### 1. `Services/Interfaces/IProfileService.cs`
```csharp
using PersonalDashboard.Models.Dtos;

namespace PersonalDashboard.Services.Interfaces;

public interface IProfileService
{
    Task<UserProfileDto> GetProfileAsync(CancellationToken ct = default);
    Task<UserProfileDto> UpdateProfileAsync(UpdateProfileDto dto, CancellationToken ct = default);
}
```

#### 2. `Services/Interfaces/IHabitService.cs`
```csharp
using PersonalDashboard.Models.Dtos;

namespace PersonalDashboard.Services.Interfaces;

public interface IHabitService
{
    Task<HabitBoardDto> GetHabitsForDateAsync(DateOnly date, CancellationToken ct = default);
    Task<HabitMonthSummaryDto> GetMonthSummaryAsync(int year, int month, CancellationToken ct = default);
    Task<HabitDto> CreateHabitAsync(CreateHabitDto dto, CancellationToken ct = default);
    Task<bool> DeactivateHabitAsync(int habitId, CancellationToken ct = default);
    Task<HabitDayToggleResultDto?> ToggleHabitCompletionAsync(int habitId, DateOnly date, CancellationToken ct = default);
}
```

#### 3. `Services/Interfaces/IEntertainmentService.cs`
```csharp
using PersonalDashboard.Models.Dtos;

namespace PersonalDashboard.Services.Interfaces;

public interface IEntertainmentService
{
    Task<EntertainmentDto> GetDailyEntertainmentAsync(DateOnly date, CancellationToken ct = default);
    Task<DrawTarotDto> DrawTarotAsync(DateOnly date, CancellationToken ct = default);
    Task<EntertainmentDto> ResetTarotAsync(DateOnly date, CancellationToken ct = default);
    Task<RollDiceDto> RollDiceAsync(DateOnly date, CancellationToken ct = default);
}
```

#### 4. `Services/Interfaces/INewsService.cs`
```csharp
using PersonalDashboard.Models.Dtos;

namespace PersonalDashboard.Services.Interfaces;

public interface INewsService
{
    Task<NewsFeedResponseDto> GetPersonalizedFeedAsync(bool forceRefresh = false, CancellationToken ct = default);
    Task<NewsFeedbackResultDto> RecordFeedbackAsync(NewsFeedbackDto dto, CancellationToken ct = default);
    Task<Dictionary<string, double>> ResetAdaptationAsync(CancellationToken ct = default);
}
```

---

### Шаг 3.3. Реализация бизнес-логики (`Services/Implementations`)

ПКМ по папке `Services/Implementations` → **Add** → **Class...** и создай 4 реализации:

#### 1. `Services/Implementations/ProfileService.cs`
```csharp
using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Models.Entities;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Services.Implementations;

public sealed class ProfileService : IProfileService
{
    public const double SelectedInterestBaseWeight = 1.4;
    public const double LikeDelta = 0.3;
    public const double DislikeDelta = 0.4;
    public const double MinWeight = 0.1;
    public const double MaxWeight = 5.0;

    private readonly AppDbContext _dbContext;

    public ProfileService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserProfileDto> GetProfileAsync(CancellationToken ct = default)
    {
        var profile = await EnsureProfileAsync(ct);
        var categories = await _dbContext.InterestCategories
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(ct);

        var weightsChanged = EnsureDefaultWeightsPopulated(profile, categories);
        if (weightsChanged)
        {
            await _dbContext.SaveChangesAsync(ct);
        }

        return MapToDto(profile, categories);
    }

    public async Task<UserProfileDto> UpdateProfileAsync(UpdateProfileDto dto, CancellationToken ct = default)
    {
        var profile = await EnsureProfileAsync(ct);
        var categories = await _dbContext.InterestCategories
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(ct);

        var validCodes = categories.ToDictionary(c => c.Code, c => c.Code, StringComparer.OrdinalIgnoreCase);

        var normalizedInterests = dto.Interests
            .Where(i => !string.IsNullOrWhiteSpace(i))
            .Select(i => i.Trim())
            .Where(validCodes.ContainsKey)
            .Select(i => validCodes[i])
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        profile.DisplayName = string.IsNullOrWhiteSpace(dto.DisplayName)
            ? "Пользователь"
            : dto.DisplayName.Trim();

        profile.BirthDate = dto.BirthDate;

        if (dto.BirthDate.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var age = CalculateExactAge(dto.BirthDate.Value, today);
            var zodiac = ResolveZodiacSign(dto.BirthDate.Value);
            profile.AgeYears = age.Years;
            profile.ZodiacSign = zodiac.Name;
        }
        else
        {
            profile.AgeYears = null;
            profile.ZodiacSign = null;
        }

        profile.Interests = normalizedInterests;

        // Пересчитываем веса с сохранением накопленного пользовательского фидбека из NewsInteractions
        var interactions = await _dbContext.NewsInteractions
            .AsNoTracking()
            .ToListAsync(ct);

        var updatedWeights = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (var category in categories)
        {
            bool isSelected = normalizedInterests.Contains(category.Code, StringComparer.OrdinalIgnoreCase);
            double baseWeight = isSelected ? SelectedInterestBaseWeight : category.DefaultWeight;

            int likes = interactions.Count(x =>
                x.Category.Equals(category.Code, StringComparison.OrdinalIgnoreCase) &&
                x.FeedbackType == NewsFeedbackType.Like);

            int dislikes = interactions.Count(x =>
                x.Category.Equals(category.Code, StringComparison.OrdinalIgnoreCase) &&
                x.FeedbackType == NewsFeedbackType.Dislike);

            double finalWeight = Math.Clamp(
                Math.Round(baseWeight + (likes * LikeDelta) - (dislikes * DislikeDelta), 2),
                MinWeight,
                MaxWeight);

            updatedWeights[category.Code] = finalWeight;
        }

        profile.CategoryWeights = updatedWeights;
        profile.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return MapToDto(profile, categories);
    }

    private async Task<UserProfile> EnsureProfileAsync(CancellationToken ct)
    {
        var profile = await _dbContext.UserProfiles.FirstOrDefaultAsync(x => x.Id == 1, ct);
        if (profile is not null)
        {
            return profile;
        }

        profile = new UserProfile
        {
            Id = 1,
            DisplayName = "Пользователь",
            Interests = new List<string>(),
            CategoryWeights = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase),
            UpdatedAtUtc = DateTime.UtcNow
        };

        _dbContext.UserProfiles.Add(profile);
        await _dbContext.SaveChangesAsync(ct);
        return profile;
    }

    private static bool EnsureDefaultWeightsPopulated(UserProfile profile, List<InterestCategory> categories)
    {
        bool changed = false;
        var weights = new Dictionary<string, double>(profile.CategoryWeights, StringComparer.OrdinalIgnoreCase);

        foreach (var category in categories)
        {
            if (!weights.ContainsKey(category.Code))
            {
                bool isSelected = profile.Interests.Contains(category.Code, StringComparer.OrdinalIgnoreCase);
                weights[category.Code] = isSelected ? SelectedInterestBaseWeight : category.DefaultWeight;
                changed = true;
            }
        }

        if (changed)
        {
            profile.CategoryWeights = weights;
            profile.UpdatedAtUtc = DateTime.UtcNow;
        }

        return changed;
    }

    private static UserProfileDto MapToDto(UserProfile profile, List<InterestCategory> categories)
    {
        AgeBreakdownDto? ageDto = null;
        ZodiacInfo? zodiacInfo = null;

        if (profile.BirthDate.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            ageDto = CalculateExactAge(profile.BirthDate.Value, today);
            zodiacInfo = ResolveZodiacSign(profile.BirthDate.Value);
        }

        var availableCategories = categories.Select(c =>
        {
            bool isSelected = profile.Interests.Contains(c.Code, StringComparer.OrdinalIgnoreCase);
            double currentWeight = profile.CategoryWeights.TryGetValue(c.Code, out var w)
                ? w
                : (isSelected ? SelectedInterestBaseWeight : c.DefaultWeight);

            return new InterestCategoryDto(
                c.Code,
                c.DisplayName,
                c.Icon,
                c.DefaultWeight,
                isSelected,
                currentWeight);
        }).ToList();

        return new UserProfileDto(
            profile.Id,
            profile.DisplayName,
            profile.BirthDate,
            ageDto,
            zodiacInfo?.Name ?? profile.ZodiacSign,
            zodiacInfo?.Symbol,
            zodiacInfo?.Element,
            profile.Interests,
            new Dictionary<string, double>(profile.CategoryWeights, StringComparer.OrdinalIgnoreCase),
            availableCategories,
            profile.UpdatedAtUtc);
    }

    public static AgeBreakdownDto CalculateExactAge(DateOnly birthDate, DateOnly referenceDate)
    {
        if (birthDate > referenceDate)
        {
            return new AgeBreakdownDto(0, 0, 0, "0 лет 0 месяцев 0 дней");
        }

        int years = referenceDate.Year - birthDate.Year;
        if (birthDate.AddYears(years) > referenceDate)
        {
            years--;
        }

        var afterYears = birthDate.AddYears(years);

        int months = (referenceDate.Year - afterYears.Year) * 12 + (referenceDate.Month - afterYears.Month);
        if (afterYears.AddMonths(months) > referenceDate)
        {
            months--;
        }

        var afterMonths = afterYears.AddMonths(months);
        int days = referenceDate.DayNumber - afterMonths.DayNumber;

        string formatted = $"{years} {Pluralize(years, "год", "года", "лет")} " +
                           $"{months} {Pluralize(months, "месяц", "месяца", "месяцев")} " +
                           $"{days} {Pluralize(days, "день", "дня", "дней")}";

        return new AgeBreakdownDto(years, months, days, formatted);
    }

    public static ZodiacInfo ResolveZodiacSign(DateOnly birthDate)
    {
        int m = birthDate.Month;
        int d = birthDate.Day;

        return (m, d) switch
        {
            (12, >= 22) or (1, <= 19) => new ZodiacInfo("Козерог", "♑", "Земля"),
            (1, >= 20) or (2, <= 18) => new ZodiacInfo("Водолей", "♒", "Воздух"),
            (2, >= 19) or (3, <= 20) => new ZodiacInfo("Рыбы", "♓", "Вода"),
            (3, >= 21) or (4, <= 19) => new ZodiacInfo("Овен", "♈", "Огонь"),
            (4, >= 20) or (5, <= 20) => new ZodiacInfo("Телец", "♉", "Земля"),
            (5, >= 21) or (6, <= 20) => new ZodiacInfo("Близнецы", "♊", "Воздух"),
            (6, >= 21) or (7, <= 22) => new ZodiacInfo("Рак", "♋", "Вода"),
            (7, >= 23) or (8, <= 22) => new ZodiacInfo("Лев", "♌", "Огонь"),
            (8, >= 23) or (9, <= 22) => new ZodiacInfo("Дева", "♍", "Земля"),
            (9, >= 23) or (10, <= 22) => new ZodiacInfo("Весы", "♎", "Воздух"),
            (10, >= 23) or (11, <= 21) => new ZodiacInfo("Скорпион", "♏", "Вода"),
            _ => new ZodiacInfo("Стрелец", "♐", "Огонь")
        };
    }

    private static string Pluralize(int value, string one, string few, string many)
    {
        int n = Math.Abs(value) % 100;
        if (n is >= 11 and <= 19) return many;
        return (n % 10) switch
        {
            1 => one,
            >= 2 and <= 4 => few,
            _ => many
        };
    }

    public sealed record ZodiacInfo(string Name, string Symbol, string Element);
}
```

#### 2. `Services/Implementations/HabitService.cs`
```csharp
using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Models.Entities;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Services.Implementations;

public sealed class HabitService : IHabitService
{
    private readonly AppDbContext _dbContext;

    public HabitService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<HabitBoardDto> GetHabitsForDateAsync(DateOnly date, CancellationToken ct = default)
    {
        var activeHabits = await _dbContext.Habits
            .AsNoTracking()
            .Where(h => h.IsActive)
            .Include(h => h.Logs)
            .OrderBy(h => h.CreatedAtUtc)
            .ToListAsync(ct);

        var serverToday = DateOnly.FromDateTime(DateTime.Now);
        var items = new List<HabitDayStatusDto>(activeHabits.Count);

        foreach (var habit in activeHabits)
        {
            var dayLog = habit.Logs.FirstOrDefault(l => l.Date == date);
            bool isCompletedOnDate = dayLog is { IsCompleted: true };

            var completedDates = habit.Logs
                .Where(l => l.IsCompleted)
                .Select(l => l.Date)
                .ToHashSet();

            var (currentStreak, bestStreak) = CalculateStreaks(completedDates, date, serverToday);

            items.Add(new HabitDayStatusDto(
                habit.Id,
                habit.Title,
                habit.Description,
                habit.Icon,
                habit.Color,
                date,
                isCompletedOnDate,
                isCompletedOnDate ? dayLog!.CompletedAtUtc : null,
                currentStreak,
                bestStreak));
        }

        int totalCount = items.Count;
        int completedCount = items.Count(i => i.IsCompleted);
        int completionPercent = totalCount == 0
            ? 0
            : (int)Math.Round(completedCount * 100.0 / totalCount);

        return new HabitBoardDto(date, completedCount, totalCount, completionPercent, items);
    }

    public async Task<HabitMonthSummaryDto> GetMonthSummaryAsync(int year, int month, CancellationToken ct = default)
    {
        if (year is < 1900 or > 2100) throw new ArgumentOutOfRangeException(nameof(year));
        if (month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));

        var startDate = new DateOnly(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        int activeHabitsCount = await _dbContext.Habits
            .AsNoTracking()
            .CountAsync(h => h.IsActive, ct);

        var logsInMonth = await _dbContext.HabitLogs
            .AsNoTracking()
            .Where(l => l.IsCompleted && l.Habit.IsActive && l.Date >= startDate && l.Date <= endDate)
            .GroupBy(l => l.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var days = logsInMonth
            .OrderBy(x => x.Date)
            .Select(x => new HabitDayProgressDto(x.Date, x.Count, activeHabitsCount))
            .ToList();

        return new HabitMonthSummaryDto(year, month, days);
    }

    public async Task<HabitDto> CreateHabitAsync(CreateHabitDto dto, CancellationToken ct = default)
    {
        string cleanTitle = dto.Title.Trim();
        if (string.IsNullOrWhiteSpace(cleanTitle))
        {
            throw new ArgumentException("Название привычки не может состоять только из пробелов.", nameof(dto));
        }

        var habit = new Habit
        {
            Title = cleanTitle,
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            Icon = string.IsNullOrWhiteSpace(dto.Icon) ? "✨" : dto.Icon.Trim(),
            Color = string.IsNullOrWhiteSpace(dto.Color) ? "#6366F1" : dto.Color.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            IsActive = true
        };

        _dbContext.Habits.Add(habit);
        await _dbContext.SaveChangesAsync(ct);

        return new HabitDto(
            habit.Id,
            habit.Title,
            habit.Description,
            habit.Icon,
            habit.Color,
            habit.CreatedAtUtc,
            habit.IsActive,
            0,
            0,
            0);
    }

    public async Task<bool> DeactivateHabitAsync(int habitId, CancellationToken ct = default)
    {
        var habit = await _dbContext.Habits.FirstOrDefaultAsync(h => h.Id == habitId && h.IsActive, ct);
        if (habit is null)
        {
            return false;
        }

        habit.IsActive = false;
        await _dbContext.SaveChangesAsync(ct);
        return true;
    }

    public async Task<HabitDayToggleResultDto?> ToggleHabitCompletionAsync(int habitId, DateOnly date, CancellationToken ct = default)
    {
        var serverToday = DateOnly.FromDateTime(DateTime.Now);
        if (date > serverToday.AddDays(1))
        {
            throw new InvalidOperationException("Нельзя отмечать выполнение привычки для будущих дат.");
        }

        var habit = await _dbContext.Habits
            .Include(h => h.Logs)
            .FirstOrDefaultAsync(h => h.Id == habitId && h.IsActive, ct);

        if (habit is null)
        {
            return null;
        }

        var existingLog = habit.Logs.FirstOrDefault(l => l.Date == date);
        bool newCompletedState;

        if (existingLog is null)
        {
            existingLog = new HabitLog
            {
                HabitId = habitId,
                Date = date,
                IsCompleted = true,
                CompletedAtUtc = DateTime.UtcNow
            };
            habit.Logs.Add(existingLog);
            newCompletedState = true;
        }
        else
        {
            existingLog.IsCompleted = !existingLog.IsCompleted;
            existingLog.CompletedAtUtc = DateTime.UtcNow;
            newCompletedState = existingLog.IsCompleted;
        }

        await _dbContext.SaveChangesAsync(ct);

        var completedDates = habit.Logs
            .Where(l => l.IsCompleted)
            .Select(l => l.Date)
            .ToHashSet();

        var (currentStreak, bestStreak) = CalculateStreaks(completedDates, date, serverToday);

        return new HabitDayToggleResultDto(
            habit.Id,
            date,
            newCompletedState,
            currentStreak,
            bestStreak);
    }

    private static (int CurrentStreak, int BestStreak) CalculateStreaks(
        HashSet<DateOnly> completedDates,
        DateOnly referenceDate,
        DateOnly serverToday)
    {
        if (completedDates.Count == 0)
        {
            return (0, 0);
        }

        // Текущий стрик отсчитывается от актуальной опорной даты: если сегодня ещё не отмечено,
        // серия не сгорает, если была отметка вчера.
        var anchor = completedDates.Contains(referenceDate) && referenceDate > serverToday
            ? referenceDate
            : serverToday;

        int currentStreak = 0;
        var cursor = completedDates.Contains(anchor) ? anchor : anchor.AddDays(-1);
        while (completedDates.Contains(cursor))
        {
            currentStreak++;
            cursor = cursor.AddDays(-1);
        }

        var sorted = completedDates.OrderBy(d => d).ToList();
        int bestStreak = 1;
        int running = 1;

        for (int i = 1; i < sorted.Count; i++)
        {
            if (sorted[i] == sorted[i - 1].AddDays(1))
            {
                running++;
                if (running > bestStreak) bestStreak = running;
            }
            else
            {
                running = 1;
            }
        }

        return (currentStreak, bestStreak);
    }
}
```

#### 3. `Services/Implementations/EntertainmentService.cs`
```csharp
using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Models.Entities;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Services.Implementations;

public sealed class EntertainmentService : IEntertainmentService
{
    public const string DisclaimerText =
        "Только для развлечения. Гороскоп, карты Таро и бросок кубика носят исключительно игровой и рефлексивный характер.";

    private static readonly string[] HoroscopeThemes =
    [
        "Удачный день для фокусировки на ключевых задачах и наведения порядка в делах.",
        "Благоприятное время для диалога, обмена идеями и поиска союзников.",
        "Интуиция поможет обойти скрытые шероховатости — доверяйте первому спокойному выводу.",
        "Хороший момент закрыть старые мелкие задачи, которые давно откладывались.",
        "Энергия дня поддерживает обучение, эксперименты и нестандартный подход.",
        "Сохраняйте ровный темп: спокойная последовательность сегодня эффективнее спешки.",
        "Небольшая пауза в середине дня поможет увидеть более простое решение сложного вопроса."
    ];

    private static readonly string[] HoroscopeAdviceBySign =
    [
        "Звезды советуют не распыляться: выберите 1–2 приоритета и доведите их до результата.",
        "Обратите внимание на детали и не стесняйтесь задавать уточняющие вопросы.",
        "Позвольте себе немного творчества даже в рутинных процессах.",
        "Вечер лучше посвятить отдыху и восстановлению внутреннего баланса."
    ];

    private readonly AppDbContext _dbContext;

    public EntertainmentService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<EntertainmentDto> GetDailyEntertainmentAsync(DateOnly date, CancellationToken ct = default)
    {
        var profile = await _dbContext.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == 1, ct);
        var entry = await EnsureDailyEntryAsync(date, profile?.ZodiacSign, ct);
        return await BuildDtoAsync(entry, ct);
    }

    public async Task<DrawTarotDto> DrawTarotAsync(DateOnly date, CancellationToken ct = default)
    {
        var profile = await _dbContext.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == 1, ct);
        var entry = await EnsureDailyEntryAsync(date, profile?.ZodiacSign, ct);

        if (entry.IsTarotLocked && !string.IsNullOrWhiteSpace(entry.TarotCardName))
        {
            var existingDto = await BuildDtoAsync(entry, ct);
            return new DrawTarotDto(
                false,
                "Карта дня уже вытянута. Нажмите «Сбросить карту», если хотите выполнить ручной сброс.",
                true,
                existingDto.TarotCard);
        }

        var allCards = await _dbContext.TarotCards.AsNoTracking().ToListAsync(ct);
        if (allCards.Count == 0)
        {
            throw new InvalidOperationException("В базе данных отсутствуют карты Таро.");
        }

        var selectedCard = allCards[Random.Shared.Next(allCards.Count)];

        entry.TarotCardId = selectedCard.Id;
        entry.TarotCardName = selectedCard.Name;
        entry.TarotCardSymbol = selectedCard.Symbol;
        entry.TarotCardMeaning = selectedCard.Meaning;
        entry.TarotCardAdvice = selectedCard.Advice;
        entry.TarotDrawnAtUtc = DateTime.UtcNow;
        entry.IsTarotLocked = true;
        entry.TarotCard = selectedCard;

        await _dbContext.SaveChangesAsync(ct);

        var cardDto = new TarotCardDto(
            selectedCard.Id,
            selectedCard.ArcanaNumber,
            selectedCard.Name,
            selectedCard.Symbol,
            selectedCard.Keywords,
            selectedCard.Meaning,
            selectedCard.Advice,
            entry.TarotDrawnAtUtc);

        return new DrawTarotDto(
            true,
            $"Вытянута карта дня: {selectedCard.Name}",
            true,
            cardDto);
    }

    public async Task<EntertainmentDto> ResetTarotAsync(DateOnly date, CancellationToken ct = default)
    {
        var profile = await _dbContext.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == 1, ct);
        var entry = await EnsureDailyEntryAsync(date, profile?.ZodiacSign, ct);

        entry.TarotCardId = null;
        entry.TarotCard = null;
        entry.TarotCardName = null;
        entry.TarotCardSymbol = null;
        entry.TarotCardMeaning = null;
        entry.TarotCardAdvice = null;
        entry.TarotDrawnAtUtc = null;
        entry.IsTarotLocked = false;
        entry.LastManualResetAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return await BuildDtoAsync(entry, ct);
    }

    public async Task<RollDiceDto> RollDiceAsync(DateOnly date, CancellationToken ct = default)
    {
        var profile = await _dbContext.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == 1, ct);
        var entry = await EnsureDailyEntryAsync(date, profile?.ZodiacSign, ct);

        int value = Random.Shared.Next(1, 7);
        var rolledAt = DateTime.UtcNow;

        entry.DiceRollValue = value;
        entry.DiceRolledAtUtc = rolledAt;

        await _dbContext.SaveChangesAsync(ct);

        string interpretation = value switch
        {
            1 => "Выпала 1 — время сделать паузу и проверить базовые вещи.",
            2 => "Выпала 2 — стоит рассмотреть альтернативу или посоветоваться.",
            3 => "Выпала 3 — нейтральный баланс: действуйте осторожно, но уверенно.",
            4 => "Выпала 4 — устойчивый результат, фундамент надежен.",
            5 => "Выпала 5 — отличный импульс! Инициатива принесет плоды.",
            _ => "Выпала 6 — максимальная удача для смелого шага!"
        };

        return new RollDiceDto(date, value, rolledAt, interpretation);
    }

    private async Task<DailyEntertainment> EnsureDailyEntryAsync(
        DateOnly date,
        string? currentZodiacSign,
        CancellationToken ct)
    {
        var entry = await _dbContext.DailyEntertainments
            .Include(x => x.TarotCard)
            .FirstOrDefaultAsync(x => x.Date == date, ct);

        bool isNew = entry is null;
        bool modified = false;

        if (entry is null)
        {
            var affirmation = await PickDailyAffirmationAsync(date, ct);
            entry = new DailyEntertainment
            {
                Date = date,
                AffirmationText = affirmation.Text,
                IsTarotLocked = false
            };
            _dbContext.DailyEntertainments.Add(entry);
            modified = true;
        }
        else if (string.IsNullOrWhiteSpace(entry.AffirmationText))
        {
            var affirmation = await PickDailyAffirmationAsync(date, ct);
            entry.AffirmationText = affirmation.Text;
            modified = true;
        }

        // Обновляем гороскоп при первом запросе или если пользователь сменил дату рождения / знак зодиака
        if (!string.Equals(entry.ZodiacSignSnapshot, currentZodiacSign, StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(entry.HoroscopeText))
        {
            entry.ZodiacSignSnapshot = currentZodiacSign;
            entry.HoroscopeText = BuildHoroscopeText(date, currentZodiacSign);
            modified = true;
        }

        if (isNew || modified)
        {
            await _dbContext.SaveChangesAsync(ct);
        }

        return entry;
    }

    private async Task<Affirmation> PickDailyAffirmationAsync(DateOnly date, CancellationToken ct)
    {
        var affirmations = await _dbContext.Affirmations
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .ToListAsync(ct);

        if (affirmations.Count == 0)
        {
            return new Affirmation
            {
                Text = "Сегодня отличный день для осознанных шагов к вашим целям.",
                FocusArea = "Фокус"
            };
        }

        int index = Math.Abs(date.DayNumber) % affirmations.Count;
        return affirmations[index];
    }

    private async Task<EntertainmentDto> BuildDtoAsync(DailyEntertainment entry, CancellationToken ct)
    {
        var matchedAffirmation = await _dbContext.Affirmations
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Text == entry.AffirmationText, ct);

        TarotCardDto? tarotDto = null;
        if (!string.IsNullOrWhiteSpace(entry.TarotCardName))
        {
            tarotDto = new TarotCardDto(
                entry.TarotCardId,
                entry.TarotCard?.ArcanaNumber,
                entry.TarotCardName,
                entry.TarotCardSymbol ?? "🃏",
                entry.TarotCard?.Keywords ?? string.Empty,
                entry.TarotCardMeaning ?? string.Empty,
                entry.TarotCardAdvice ?? string.Empty,
                entry.TarotDrawnAtUtc);
        }

        return new EntertainmentDto(
            entry.Date,
            DisclaimerText,
            entry.AffirmationText,
            matchedAffirmation?.FocusArea ?? "Настрой дня",
            entry.ZodiacSignSnapshot,
            entry.HoroscopeText ?? BuildHoroscopeText(entry.Date, entry.ZodiacSignSnapshot),
            tarotDto,
            entry.IsTarotLocked,
            !entry.IsTarotLocked,
            entry.LastManualResetAtUtc,
            entry.DiceRollValue,
            entry.DiceRolledAtUtc);
    }

    private static string BuildHoroscopeText(DateOnly date, string? zodiacSign)
    {
        if (string.IsNullOrWhiteSpace(zodiacSign))
        {
            return "Укажите дату рождения в профиле, чтобы получать персональный гороскоп на каждый день (только для развлечения).";
        }

        int seed = Math.Abs(HashCode.Combine(date.DayNumber, zodiacSign));
        string theme = HoroscopeThemes[seed % HoroscopeThemes.Length];
        string advice = HoroscopeAdviceBySign[(seed / 7) % HoroscopeAdviceBySign.Length];

        return $"{zodiacSign} ({date:dd.MM}): {theme} {advice} [Только для развлечения]";
    }
}
```

#### 4. `Services/Implementations/NewsService.cs`
```csharp
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.ServiceModel.Syndication;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PersonalDashboard.Data;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Models.Entities;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Services.Implementations;

public sealed class NewsService : INewsService
{
    private const string FreshCacheKey = "rss_raw_articles_fresh";
    private const string StaleBackupCacheKey = "rss_raw_articles_stale_backup";
    private static readonly TimeSpan FreshCacheDuration = TimeSpan.FromMinutes(20);
    private static readonly TimeSpan StaleBackupDuration = TimeSpan.FromHours(24);

    private static readonly Regex HtmlTagRegex = new("<[^>]*>", RegexOptions.Compiled);
    private static readonly Regex MultiWhitespaceRegex = new(@"\s+", RegexOptions.Compiled);

    private static readonly IReadOnlyList<RssFeedSource> FeedSources =
    [
        new("IT", "Хабр", "https://habr.com/ru/rss/articles/?fl=ru"),
        new("Tech", "3DNews", "https://3dnews.ru/news/rss/"),
        new("Science", "N+1", "https://nplus1.ru/rss"),
        new("Business", "Ведомости", "https://www.vedomosti.ru/rss/news"),
        new("World", "Lenta.ru", "https://lenta.ru/rss/news"),
        new("Design", "Хабр Дизайн", "https://habr.com/ru/rss/flows/design/articles/?fl=ru")
    ];

    private readonly AppDbContext _dbContext;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<NewsService> _logger;

    public NewsService(
        AppDbContext dbContext,
        IHttpClientFactory httpClientFactory,
        IMemoryCache cache,
        ILogger<NewsService> logger)
    {
        _dbContext = dbContext;
        _httpClientFactory = httpClientFactory;
        _cache = cache;
        _logger = logger;
    }

    public async Task<NewsFeedResponseDto> GetPersonalizedFeedAsync(
        bool forceRefresh = false,
        CancellationToken ct = default)
    {
        var (rawArticles, isFromCache, isDegraded, failedSources, fetchedAtUtc, statusMessage) =
            await GetRawArticlesAsync(forceRefresh, ct);

        var profile = await _dbContext.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == 1, ct);
        var categories = await _dbContext.InterestCategories.AsNoTracking().ToListAsync(ct);
        var interactions = await _dbContext.NewsInteractions.AsNoTracking().ToListAsync(ct);

        var categoryDisplayMap = categories.ToDictionary(
            c => c.Code,
            c => c.DisplayName,
            StringComparer.OrdinalIgnoreCase);

        var userInterests = profile?.Interests ?? new List<string>();
        var effectiveWeights = BuildEffectiveWeights(categories, userInterests, profile?.CategoryWeights, interactions);

        var interactionByHash = interactions.ToDictionary(x => x.ArticleHash, x => x.FeedbackType);

        var nowUtc = DateTime.UtcNow;
        var scoredItems = new List<NewsItemDto>(rawArticles.Count);

        foreach (var raw in rawArticles)
        {
            double categoryWeight = effectiveWeights.TryGetValue(raw.Category, out var w) ? w : 1.0;

            double ageHours = Math.Max(0, (nowUtc - raw.PublishedAtUtc).TotalHours);
            double freshnessBonus = Math.Round(Math.Max(0, 0.35 - (ageHours * 0.01)), 2);

            interactionByHash.TryGetValue(raw.ArticleHash, out var articleFeedback);
            NewsFeedbackType? nullableFeedback = interactionByHash.ContainsKey(raw.ArticleHash)
                ? articleFeedback
                : null;

            double directFeedbackBonus = nullableFeedback switch
            {
                NewsFeedbackType.Like => 0.5,
                NewsFeedbackType.Dislike => -2.0,
                _ => 0.0
            };

            double totalScore = Math.Round(categoryWeight + freshnessBonus + directFeedbackBonus, 2);

            bool isExplicitInterest = userInterests.Contains(raw.Category, StringComparer.OrdinalIgnoreCase);
            int likesInCat = interactions.Count(x =>
                x.Category.Equals(raw.Category, StringComparison.OrdinalIgnoreCase) &&
                x.FeedbackType == NewsFeedbackType.Like);
            int dislikesInCat = interactions.Count(x =>
                x.Category.Equals(raw.Category, StringComparison.OrdinalIgnoreCase) &&
                x.FeedbackType == NewsFeedbackType.Dislike);

            int percentDelta = (int)Math.Round((categoryWeight - 1.0) * 100);
            string displayName = categoryDisplayMap.TryGetValue(raw.Category, out var dn) ? dn : raw.Category;

            string explainReason = BuildExplainReason(
                displayName,
                categoryWeight,
                percentDelta,
                isExplicitInterest,
                likesInCat,
                dislikesInCat);

            var details = new NewsExplainDetailsDto(
                categoryWeight,
                percentDelta,
                isExplicitInterest,
                likesInCat,
                dislikesInCat,
                freshnessBonus);

            scoredItems.Add(new NewsItemDto(
                raw.ArticleHash,
                raw.Title,
                raw.Summary,
                raw.Url,
                raw.SourceName,
                raw.Category,
                displayName,
                raw.PublishedAtUtc,
                totalScore,
                explainReason,
                details,
                nullableFeedback));
        }

        var orderedItems = scoredItems
            .OrderByDescending(i => i.RelevanceScore)
            .ThenByDescending(i => i.PublishedAtUtc)
            .Take(30)
            .ToList();

        return new NewsFeedResponseDto(
            orderedItems,
            isDegraded,
            isFromCache,
            statusMessage,
            failedSources,
            fetchedAtUtc,
            effectiveWeights);
    }

    public async Task<NewsFeedbackResultDto> RecordFeedbackAsync(
        NewsFeedbackDto dto,
        CancellationToken ct = default)
    {
        var categories = await _dbContext.InterestCategories.AsNoTracking().ToListAsync(ct);
        var canonicalCategory = categories
            .FirstOrDefault(c => c.Code.Equals(dto.Category.Trim(), StringComparison.OrdinalIgnoreCase))
            ?.Code ?? dto.Category.Trim();

        string normalizedUrl = dto.ArticleUrl.Trim();
        string hash = ComputeSha256(normalizedUrl);

        var existing = await _dbContext.NewsInteractions
            .FirstOrDefaultAsync(x => x.ArticleHash == hash, ct);

        if (existing is null)
        {
            _dbContext.NewsInteractions.Add(new NewsInteraction
            {
                ArticleUrl = normalizedUrl,
                ArticleHash = hash,
                ArticleTitle = dto.ArticleTitle.Trim(),
                Category = canonicalCategory,
                FeedbackType = dto.FeedbackType,
                InteractedAtUtc = DateTime.UtcNow
            });
        }
        else
        {
            existing.FeedbackType = dto.FeedbackType;
            existing.Category = canonicalCategory;
            existing.ArticleTitle = string.IsNullOrWhiteSpace(dto.ArticleTitle)
                ? existing.ArticleTitle
                : dto.ArticleTitle.Trim();
            existing.InteractedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);

        var profile = await _dbContext.UserProfiles.FirstOrDefaultAsync(x => x.Id == 1, ct);
        if (profile is null)
        {
            profile = new UserProfile { Id = 1, DisplayName = "Пользователь" };
            _dbContext.UserProfiles.Add(profile);
        }

        var allInteractions = await _dbContext.NewsInteractions.AsNoTracking().ToListAsync(ct);
        var updatedWeights = BuildEffectiveWeights(categories, profile.Interests, null, allInteractions);

        profile.CategoryWeights = updatedWeights;
        profile.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        double newWeight = updatedWeights.TryGetValue(canonicalCategory, out var w) ? w : 1.0;
        string actionLabel = dto.FeedbackType == NewsFeedbackType.Like
            ? "Интересно (+0.3 к весу)"
            : "Не интересно (-0.4 к весу)";

        return new NewsFeedbackResultDto(
            hash,
            canonicalCategory,
            dto.FeedbackType,
            newWeight,
            updatedWeights,
            $"Учтено: {actionLabel} для категории «{canonicalCategory}»");
    }

    public async Task<Dictionary<string, double>> ResetAdaptationAsync(CancellationToken ct = default)
    {
        var allInteractions = await _dbContext.NewsInteractions.ToListAsync(ct);
        if (allInteractions.Count > 0)
        {
            _dbContext.NewsInteractions.RemoveRange(allInteractions);
        }

        var categories = await _dbContext.InterestCategories.AsNoTracking().ToListAsync(ct);
        var profile = await _dbContext.UserProfiles.FirstOrDefaultAsync(x => x.Id == 1, ct);

        var resetWeights = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        var userInterests = profile?.Interests ?? new List<string>();

        foreach (var cat in categories)
        {
            bool isSelected = userInterests.Contains(cat.Code, StringComparer.OrdinalIgnoreCase);
            resetWeights[cat.Code] = isSelected ? ProfileService.SelectedInterestBaseWeight : cat.DefaultWeight;
        }

        if (profile is not null)
        {
            profile.CategoryWeights = resetWeights;
            profile.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);
        return resetWeights;
    }

    private async Task<CachedFeedPayload> GetRawArticlesAsync(bool forceRefresh, CancellationToken ct)
    {
        if (!forceRefresh && _cache.TryGetValue(FreshCacheKey, out CachedFeedPayload? freshCached) && freshCached is not null)
        {
            return freshCached with { IsFromCache = true };
        }

        var fetchTasks = FeedSources.Select(source => FetchSingleFeedAsync(source, ct)).ToArray();
        var results = await Task.WhenAll(fetchTasks);

        var articles = new List<RawNewsArticle>();
        var failedSources = new List<string>();

        foreach (var result in results)
        {
            if (result.Succeeded)
            {
                articles.AddRange(result.Articles);
            }
            else
            {
                failedSources.Add(result.SourceName);
            }
        }

        var now = DateTime.UtcNow;

        // Если ни один источник не ответил — Graceful Degradation через резервный кеш
        if (articles.Count == 0 && failedSources.Count == FeedSources.Count)
        {
            if (_cache.TryGetValue(StaleBackupCacheKey, out CachedFeedPayload? backup) && backup is not null)
            {
                return backup with
                {
                    IsFromCache = true,
                    IsDegraded = true,
                    FailedSources = failedSources,
                    StatusMessage = "Внешние RSS-источники временно недоступны. Показана сохраненная подборка."
                };
            }

            return new CachedFeedPayload(
                new List<RawNewsArticle>(),
                IsFromCache: false,
                IsDegraded: true,
                failedSources,
                now,
                "Не удалось загрузить новости: проверьте подключение к интернету и повторите попытку.");
        }

        // Убираем возможные дубликаты по хешу ссылки
        var deduplicated = articles
            .GroupBy(a => a.ArticleHash)
            .Select(g => g.First())
            .ToList();

        bool isPartialDegradation = failedSources.Count > 0;
        string? statusMessage = isPartialDegradation
            ? $"Часть источников временно не отвечает ({string.Join(", ", failedSources)}). Показаны доступные новости."
            : null;

        var payload = new CachedFeedPayload(
            deduplicated,
            IsFromCache: false,
            IsDegraded: isPartialDegradation,
            failedSources,
            now,
            statusMessage);

        _cache.Set(FreshCacheKey, payload, FreshCacheDuration);
        _cache.Set(StaleBackupCacheKey, payload, StaleBackupDuration);

        return payload;
    }

    private async Task<FeedFetchResult> FetchSingleFeedAsync(RssFeedSource source, CancellationToken ct)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("RssClient");
            using var response = await client.GetAsync(source.Url, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("RSS источник {Source} вернул HTTP {StatusCode}", source.SourceName, (int)response.StatusCode);
                return new FeedFetchResult(source.SourceName, false, []);
            }

            string xmlContent = await response.Content.ReadAsStringAsync(ct);
            if (string.IsNullOrWhiteSpace(xmlContent))
            {
                return new FeedFetchResult(source.SourceName, false, []);
            }

            var parsed = ParseFeedXml(xmlContent, source);
            return new FeedFetchResult(source.SourceName, true, parsed);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Ошибка загрузки или парсинга RSS источника {Source}", source.SourceName);
            return new FeedFetchResult(source.SourceName, false, []);
        }
    }

    private List<RawNewsArticle> ParseFeedXml(string xmlContent, RssFeedSource source)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Ignore,
            IgnoreComments = true,
            IgnoreWhitespace = true
        };

        try
        {
            using var stringReader = new StringReader(xmlContent.TrimStart('\uFEFF', ' ', '\t', '\r', '\n'));
            using var xmlReader = XmlReader.Create(stringReader, settings);
            var feed = SyndicationFeed.Load(xmlReader);

            var items = new List<RawNewsArticle>();
            foreach (var item in feed.Items.Take(10))
            {
                string title = CleanText(item.Title?.Text);
                string? url = item.Links.FirstOrDefault(l => l.RelationshipType == "alternate")?.Uri?.ToString()
                              ?? item.Links.FirstOrDefault()?.Uri?.ToString()
                              ?? item.Id;

                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(url) || !Uri.IsWellFormedUriString(url, UriKind.Absolute))
                {
                    continue;
                }

                string rawSummary = item.Summary?.Text
                                    ?? (item.Content is TextSyndicationContent textContent ? textContent.Text : string.Empty);

                string summary = Truncate(CleanText(rawSummary), 220);

                DateTime publishedUtc = item.PublishDate != DateTimeOffset.MinValue
                    ? item.PublishDate.UtcDateTime
                    : (item.LastUpdatedTime != DateTimeOffset.MinValue ? item.LastUpdatedTime.UtcDateTime : DateTime.UtcNow);

                items.Add(new RawNewsArticle(
                    ComputeSha256(url),
                    title,
                    summary,
                    url,
                    source.SourceName,
                    source.CategoryCode,
                    publishedUtc));
            }

            return items;
        }
        catch (Exception ex)
        {
            // Fallback через XDocument для лент с нестандартными датами в отдельных тегах <item>
            _logger.LogDebug(ex, "SyndicationFeed не смог распарсить {Source}, переключаемся на XDocument fallback", source.SourceName);
            return ParseWithXDocumentFallback(xmlContent, source);
        }
    }

    private static List<RawNewsArticle> ParseWithXDocumentFallback(string xmlContent, RssFeedSource source)
    {
        var doc = XDocument.Parse(xmlContent.TrimStart('\uFEFF', ' ', '\t', '\r', '\n'));
        var items = new List<RawNewsArticle>();

        foreach (var itemEl in doc.Descendants().Where(e => e.Name.LocalName == "item").Take(10))
        {
            string title = CleanText(itemEl.Elements().FirstOrDefault(e => e.Name.LocalName == "title")?.Value);
            string link = itemEl.Elements().FirstOrDefault(e => e.Name.LocalName == "link")?.Value?.Trim() ?? string.Empty;
            string desc = CleanText(itemEl.Elements().FirstOrDefault(e => e.Name.LocalName == "description")?.Value);
            string pubDateStr = itemEl.Elements().FirstOrDefault(e => e.Name.LocalName == "pubDate")?.Value ?? string.Empty;

            if (string.IsNullOrWhiteSpace(title) || !Uri.IsWellFormedUriString(link, UriKind.Absolute))
            {
                continue;
            }

            DateTime publishedUtc = DateTimeOffset.TryParse(pubDateStr, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var dto)
                ? dto.UtcDateTime
                : DateTime.UtcNow;

            items.Add(new RawNewsArticle(
                ComputeSha256(link),
                title,
                Truncate(desc, 220),
                link,
                source.SourceName,
                source.CategoryCode,
                publishedUtc));
        }

        return items;
    }

    private static Dictionary<string, double> BuildEffectiveWeights(
        List<InterestCategory> categories,
        List<string> userInterests,
        Dictionary<string, double>? storedWeights,
        List<NewsInteraction> interactions)
    {
        var result = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

        foreach (var category in categories)
        {
            bool isSelected = userInterests.Contains(category.Code, StringComparer.OrdinalIgnoreCase);
            double baseWeight = isSelected ? ProfileService.SelectedInterestBaseWeight : category.DefaultWeight;

            int likes = interactions.Count(x =>
                x.Category.Equals(category.Code, StringComparison.OrdinalIgnoreCase) &&
                x.FeedbackType == NewsFeedbackType.Like);

            int dislikes = interactions.Count(x =>
                x.Category.Equals(category.Code, StringComparison.OrdinalIgnoreCase) &&
                x.FeedbackType == NewsFeedbackType.Dislike);

            double computed = Math.Clamp(
                Math.Round(baseWeight + (likes * ProfileService.LikeDelta) - (dislikes * ProfileService.DislikeDelta), 2),
                ProfileService.MinWeight,
                ProfileService.MaxWeight);

            if (interactions.Count == 0 && storedWeights is not null && storedWeights.TryGetValue(category.Code, out var stored))
            {
                result[category.Code] = stored;
            }
            else
            {
                result[category.Code] = computed;
            }
        }

        return result;
    }

    private static string BuildExplainReason(
        string categoryDisplayName,
        double weight,
        int percentDelta,
        bool isExplicitInterest,
        int likesInCategory,
        int dislikesInCategory)
    {
        string deltaText = percentDelta switch
        {
            > 0 => $"+{percentDelta}%",
            < 0 => $"{percentDelta}%",
            _ => "базовый"
        };

        if (isExplicitInterest && likesInCategory > 0)
        {
            return $"Высокий вес интереса «{categoryDisplayName}» ({deltaText}), отмечено похожих: {likesInCategory}";
        }

        if (isExplicitInterest)
        {
            return $"Ваш выбранный интерес: «{categoryDisplayName}» (вес: {weight:F1}, {deltaText})";
        }

        if (likesInCategory > 0)
        {
            return $"Повышенный вес «{categoryDisplayName}» ({deltaText}), позитивных оценок: {likesInCategory}";
        }

        if (dislikesInCategory > 0)
        {
            return $"Сниженный приоритет «{categoryDisplayName}» ({deltaText}), дизлайков: {dislikesInCategory}";
        }

        return $"Базовая подборка по теме «{categoryDisplayName}» (вес: {weight:F1})";
    }

    private static string CleanText(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        string withoutHtml = HtmlTagRegex.Replace(raw, " ");
        string decoded = WebUtility.HtmlDecode(withoutHtml);
        return MultiWhitespaceRegex.Replace(decoded, " ").Trim();
    }

    private static string Truncate(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text) || text.Length <= maxLength) return text;
        return string.Concat(text.AsSpan(0, maxLength - 3).TrimEnd(), "...");
    }

    private static string ComputeSha256(string input)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }

    private sealed record RssFeedSource(string CategoryCode, string SourceName, string Url);

    private sealed record RawNewsArticle(
        string ArticleHash,
        string Title,
        string Summary,
        string Url,
        string SourceName,
        string Category,
        DateTime PublishedAtUtc);

    private sealed record FeedFetchResult(
        string SourceName,
        bool Succeeded,
        List<RawNewsArticle> Articles);

    private sealed record CachedFeedPayload(
        List<RawNewsArticle> Articles,
        bool IsFromCache,
        bool IsDegraded,
        List<string> FailedSources,
        DateTime FetchedAtUtc,
        string? StatusMessage);
}
```

---

### Шаг 3.4. Регистрация сервисов, `IMemoryCache` и `HttpClient` в `Program.cs`

Обнови `Program.cs` целиком:

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;
using PersonalDashboard.Services.Implementations;
using PersonalDashboard.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Строка подключения 'DefaultConnection' не найдена в appsettings.json.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// Кеширование RSS-лент в оперативной памяти
builder.Services.AddMemoryCache();

// Именованный HttpClient с таймаутом и User-Agent для парсинга RSS
builder.Services.AddHttpClient("RssClient", client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("PersonalDashboard/1.0 (+https://localhost; .NET 8 RSS Reader)");
    client.DefaultRequestHeaders.Accept.ParseAdd("application/rss+xml, application/xml, text/xml, */*;q=0.8");
});

// Регистрация бизнес-сервисов со временем жизни Scoped
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IHabitService, HabitService>();
builder.Services.AddScoped<IEntertainmentService, EntertainmentService>();
builder.Services.AddScoped<INewsService, NewsService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
```

---

### Шаг 3.5. Проверка компиляции
Нажми **Ctrl + Shift + B** в Visual Studio 2022 и убедись, что в окне **Output** указано:
`Build: 1 succeeded, 0 failed, 0 up-to-date, 0 skipped` (и `0 Errors` в **Error List**).

---

### Чеклист выполненного на ФАЗЕ 3:
- [x] Созданы строгие типизированные DTO (`ProfileDtos.cs`, `HabitDtos.cs`, `EntertainmentDtos.cs`, `NewsDtos.cs`) с валидацией входных моделей.
- [x] Созданы интерфейсы (`IProfileService`, `IHabitService`, `IEntertainmentService`, `INewsService`) в `Services/Interfaces`.
- [x] Реализован `ProfileService` (точный календарный возраст годы/месяцы/дни, 12 знаков зодиака, синхронизация базовых весов с интересами).
- [x] Реализован `HabitService` (создание, мягкое удаление, переключение на конкретную дату `DateOnly`, подсчет `CurrentStreak` и `BestStreak`, сводка за месяц для календаря).
- [x] Реализован `EntertainmentService` (аффирмации, персональный гороскоп с дисклеймером, вытягивание/блокировка/сброс Таро, бросок кубика D6).
- [x] Реализован `NewsService` (параллельный парсинг реальных RSS с fallback-парсером, `IMemoryCache` + резервный кеш, адаптивный скоринг, Explainable AI и Graceful Degradation).
- [x] Все сервисы, `IMemoryCache` и `HttpClient` зарегистрированы в `Program.cs`.

Скомпилировалось? Переходим к следующему шагу (ФАЗА 4: Разработка REST API контроллеров и тестирование через Swagger)?

---

## You

Отличные новости! Вся бизнес-логика, сервисы и DTO скомпилированы чисто (0 ошибок, 0 предупреждений). Архитектурный фундамент готов.

Переходим к **ФАЗЕ 4: Разработка REST API контроллеров и тестирование через Swagger UI**.

Нам нужно предоставить фронтенду чистый, безопасный и строго типизированный REST API со стандартизированными HTTP-статусами (200 OK, 201 Created, 204 No Content, 400 Bad Request, 404 Not Found), поддержкой `CancellationToken` и атрибутами OpenAPI/Swagger (`[ProducesResponseType]`).

Реализуй следующие контроллеры в папке `Controllers/`:

---

### 1. `ProfileController` (`/api/profile`)
- `GET /api/profile` — получение текущего профиля (возраст, знак зодиака, интересы, вычисленные веса).
- `PUT /api/profile` — обновление данных (валидация даты рождения, сохранение имени и выбранных категорий интересов).
- `GET /api/profile/categories` — получение полного каталога доступных сфер интересов из справочника БД с их иконками для отрисовки в UI.

### 2. `HabitsController` (`/api/habits`)
- `GET /api/habits?date=YYYY-MM-DD` — получение списка всех привычек с признаком выполнения `isCompleted` именно на переданную дату, а также общим процентом выполнения дня и текущими стриками (`currentStreak`).
- `POST /api/habits` — создание новой привычки (название, описание, цвет, иконка). Возврат `201 Created`.
- `DELETE /api/habits/{id}` — мягкое удаление / деактивация привычки.
- `POST /api/habits/{id}/toggle?date=YYYY-MM-DD` — атомарное переключение статуса выполнения (выполнено / снято) на конкретную дату.
- `GET /api/habits/calendar-summary?year=YYYY&month=MM` — сводная статистика выполнения по дням месяца для подсветки активных дней в интерактивном календаре.

### 3. `EntertainmentController` (`/api/entertainment`)
- `GET /api/entertainment?date=YYYY-MM-DD` — получение развлекательного снапшота на день: ежедневная аффирмация, персональный гороскоп (с пометкой о развлекательном характере), текущее состояние карты Таро и кубика.
- `POST /api/entertainment/tarot/draw?date=YYYY-MM-DD` — вытягивание карты Таро. Если карта на этот день уже вытянута — возвращать заблокированное состояние с объяснением правила «1 карта в день».
- `POST /api/entertainment/tarot/reset?date=YYYY-MM-DD` — ручной сброс блокировки карты Таро на день (требование ТЗ для проверки и демонстрации).
- `POST /api/entertainment/dice/roll?date=YYYY-MM-DD` — бросок кубика D6 (генерация 1–6 с фиксацией в БД).

### 4. `NewsController` (`/api/news`)
- `GET /api/news?forceRefresh=false` — получение персонализированной подборки новостей, отранжированной алгоритмом скоринга, с блоком "Explainable AI" (`recommendationReason`) для каждой новости, а также статусом источника (успешно / fallback / ошибка сети).
- `POST /api/news/feedback` — фиксация реакции пользователя («Интересно» / «Не интересно»), немедленная адаптация весов категории и пересчет скоринга.
- `POST /api/news/reset-adaptation` — сброс накопленных весов реакций к базовым настройкам интересов профиля.

---

### ТРЕБОВАНИЯ К КОДУ:
1. Выдай полный C#-код каждого контроллера без сокращений.
2. Корректно обрабатывай привязку параметра даты `DateOnly` из Query String (с дефолтным значением на сегодня `DateOnly.FromDateTime(DateTime.UtcNow)` при отсутствии параметра).
3. Добавь обработку пограничных случаев (например, обращение к несуществующему `habitId` должно возвращать `404 Not Found`).
4. Подготовь **сценарий верификации через Swagger UI** (`/swagger`): последовательный чеклист запросов, чтобы мы убедились в 100% работоспособности всей системы перед началом верстки фронтенда (Фаза 5).

Жду код контроллеров и инструкции по тестированию!

---

## AI Studio

Отлично! С таким фундаментом мы легко и элегантно выведем бизнес-логику наружу через тонкий транспортный слой (REST API).

В качестве Lead Architect отмечу ключевые решения в наших контроллерах:
1. **Тонкие контроллеры:** никакой бизнес-логики и прямых обращений к `AppDbContext` — только маршрутизация, валидация входных параметров, привязка `CancellationToken` и маппинг исключений в стандартизированные HTTP-статусы (`200`, `201`, `204`, `400`, `404`).
2. **Привязка `DateOnly` из Query String:** ASP.NET Core 8 нативно парсит `?date=YYYY-MM-DD`, а при отсутствии параметра мы аккуратно подставляем `DateOnly.FromDateTime(DateTime.UtcNow)`. Некорректный формат даты автоматически отклоняется инфраструктурой `[ApiController]` с ответом `400 Bad Request`.
3. **OpenAPI / Swagger контракты:** все методы размечены атрибутами `[ProducesResponseType]` для точной документации и последующей отладки.

---

### Шаг 4.1. Создание контроллеров (`Controllers/`)

В **Solution Explorer** нажимай ПКМ по папке `Controllers` → **Add** → **Controller...** → **API Controller - Empty** и создай 4 файла:

#### 1. `Controllers/ProfileController.cs`
```csharp
using Microsoft.AspNetCore.Mvc;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UserProfileDto>> GetProfile(CancellationToken ct)
    {
        var profile = await _profileService.GetProfileAsync(ct);
        return Ok(profile);
    }

    [HttpPut]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserProfileDto>> UpdateProfile(
        [FromBody] UpdateProfileDto dto,
        CancellationToken ct)
    {
        var updated = await _profileService.UpdateProfileAsync(dto, ct);
        return Ok(updated);
    }

    [HttpGet("categories")]
    [ProducesResponseType(typeof(List<InterestCategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<InterestCategoryDto>>> GetCategories(CancellationToken ct)
    {
        var profile = await _profileService.GetProfileAsync(ct);
        return Ok(profile.AvailableCategories);
    }
}
```

#### 2. `Controllers/HabitsController.cs`
```csharp
using Microsoft.AspNetCore.Mvc;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HabitsController : ControllerBase
{
    private readonly IHabitService _habitService;

    public HabitsController(IHabitService habitService)
    {
        _habitService = habitService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(HabitBoardDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<HabitBoardDto>> GetHabits(
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var board = await _habitService.GetHabitsForDateAsync(targetDate, ct);
        return Ok(board);
    }

    [HttpPost]
    [ProducesResponseType(typeof(HabitDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<HabitDto>> CreateHabit(
        [FromBody] CreateHabitDto dto,
        CancellationToken ct)
    {
        try
        {
            var created = await _habitService.CreateHabitAsync(dto, ct);
            var todayStr = DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd");
            return CreatedAtAction(nameof(GetHabits), new { date = todayStr }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Некорректные данные привычки",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteHabit(int id, CancellationToken ct)
    {
        bool deleted = await _habitService.DeactivateHabitAsync(id, ct);
        if (!deleted)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Привычка не найдена",
                Detail = $"Активная привычка с ID {id} не найдена.",
                Status = StatusCodes.Status404NotFound
            });
        }

        return NoContent();
    }

    [HttpPost("{id:int}/toggle")]
    [ProducesResponseType(typeof(HabitDayToggleResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HabitDayToggleResultDto>> ToggleHabit(
        int id,
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);

        try
        {
            var result = await _habitService.ToggleHabitCompletionAsync(id, targetDate, ct);
            if (result is null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Привычка не найдена",
                    Detail = $"Активная привычка с ID {id} не найдена.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Операция недопустима для выбранной даты",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    [HttpGet("calendar-summary")]
    [ProducesResponseType(typeof(HabitMonthSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<HabitMonthSummaryDto>> GetCalendarSummary(
        [FromQuery] int? year,
        [FromQuery] int? month,
        CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        int targetYear = year ?? now.Year;
        int targetMonth = month ?? now.Month;

        if (targetYear is < 1900 or > 2100 || targetMonth is < 1 or > 12)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Некорректный период календаря",
                Detail = "Параметр year должен быть в диапазоне 1900..2100, а month — от 1 до 12.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var summary = await _habitService.GetMonthSummaryAsync(targetYear, targetMonth, ct);
        return Ok(summary);
    }
}
```

#### 3. `Controllers/EntertainmentController.cs`
```csharp
using Microsoft.AspNetCore.Mvc;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EntertainmentController : ControllerBase
{
    private readonly IEntertainmentService _entertainmentService;

    public EntertainmentController(IEntertainmentService entertainmentService)
    {
        _entertainmentService = entertainmentService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(EntertainmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EntertainmentDto>> GetDaily(
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await _entertainmentService.GetDailyEntertainmentAsync(targetDate, ct);
        return Ok(result);
    }

    [HttpPost("tarot/draw")]
    [ProducesResponseType(typeof(DrawTarotDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DrawTarotDto>> DrawTarot(
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await _entertainmentService.DrawTarotAsync(targetDate, ct);
        return Ok(result);
    }

    [HttpPost("tarot/reset")]
    [ProducesResponseType(typeof(EntertainmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EntertainmentDto>> ResetTarot(
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await _entertainmentService.ResetTarotAsync(targetDate, ct);
        return Ok(result);
    }

    [HttpPost("dice/roll")]
    [ProducesResponseType(typeof(RollDiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RollDiceDto>> RollDice(
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await _entertainmentService.RollDiceAsync(targetDate, ct);
        return Ok(result);
    }
}
```

#### 4. `Controllers/NewsController.cs`
```csharp
using Microsoft.AspNetCore.Mvc;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class NewsController : ControllerBase
{
    private readonly INewsService _newsService;

    public NewsController(INewsService newsService)
    {
        _newsService = newsService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(NewsFeedResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<NewsFeedResponseDto>> GetFeed(
        [FromQuery] bool forceRefresh = false,
        CancellationToken ct = default)
    {
        var feed = await _newsService.GetPersonalizedFeedAsync(forceRefresh, ct);
        return Ok(feed);
    }

    [HttpPost("feedback")]
    [ProducesResponseType(typeof(NewsFeedbackResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NewsFeedbackResultDto>> RecordFeedback(
        [FromBody] NewsFeedbackDto dto,
        CancellationToken ct)
    {
        if (!Uri.TryCreate(dto.ArticleUrl?.Trim(), UriKind.Absolute, out var parsedUri) ||
            (parsedUri.Scheme != Uri.UriSchemeHttp && parsedUri.Scheme != Uri.UriSchemeHttps))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Некорректный URL статьи",
                Detail = "Поле articleUrl должно содержать валидный HTTP/HTTPS адрес.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var result = await _newsService.RecordFeedbackAsync(dto, ct);
        return Ok(result);
    }

    [HttpPost("reset-adaptation")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ResetAdaptation(CancellationToken ct)
    {
        var resetWeights = await _newsService.ResetAdaptationAsync(ct);
        return Ok(new
        {
            message = "Веса рекомендаций сброшены к базовым настройкам интересов профиля.",
            weights = resetWeights
        });
    }
}
```

---

### Шаг 4.2. Сборка и сквозная верификация через Swagger UI

1. Нажми **Ctrl + Shift + B** и убедись, что решение собирается без ошибок.
2. Запусти проект клавишей **F5**, затем перейди в браузере по адресу `/swagger` (или кликни на ссылку **Открыть Swagger UI →** на нашей стартовой странице).

Выполни последовательно следующий **тест-план в Swagger UI** (через кнопку **Try it out** → **Execute**):

#### Сценарий 1: Профиль и Астро-расчеты (`Profile`)
1. **`GET /api/profile/categories`** → убедись, что возвращается 6 категорий с иконками (`IT`, `Tech`, `Science`, `World`, `Business`, `Design`).
2. **`PUT /api/profile` (проверка валидации):** отправь `"birthDate": "2099-01-01"` → ожидай **`400 Bad Request`** с сообщением о дате в будущем.
3. **`PUT /api/profile` (валидный запрос):** отправь тело:
   ```json
   {
     "displayName": "Алексей",
     "birthDate": "1995-07-28",
     "interests": ["IT", "Science"]
   }
   ```
   → ожидай **`200 OK`**, точный возраст (`years`, `months`, `days`), знак зодиака `Лев` (`♌`, `Огонь`), и веса `IT: 1.4`, `Science: 1.4`, остальные `1.0`.

#### Сценарий 2: Привычки и Календарь (`Habits`)
4. **`POST /api/habits`** → создай 2 привычки (например, `"Утренняя зарядка"` и `"Чтение 20 минут"`). Ожидай **`201 Created`** и запомни их `id` (например, `1` и `2`).
5. **`POST /api/habits/1/toggle`** (без параметров — на сегодня) и **`POST /api/habits/1/toggle?date=YYYY-MM-DD`** (подставь вчерашнюю дату!) → оба раза **`200 OK`**, во втором ответе `currentStreak` станет `2`!
6. **`POST /api/habits/9999/toggle`** → проверь обработку ошибки: ожидай **`404 Not Found`**.
7. **`GET /api/habits/calendar-summary`** → проверь, что по вчерашней и сегодняшней дате отобразился `completedCount: 1`, `totalActiveHabits: 2`.
8. **`DELETE /api/habits/2`** → ожидай **`204 No Content`**. Повторный `DELETE /api/habits/2` должен вернуть **`404 Not Found`**.

#### Сценарий 3: Развлечения и Таро (`Entertainment`)
9. **`GET /api/entertainment`** → проверь, что в ответе есть `disclaimer` (*"Только для развлечения..."*), `affirmationText`, а `horoscopeText` автоматически сформирован для знака `Лев`.
10. **`POST /api/entertainment/tarot/draw`** → вытяни карту (`success: true`, `isTarotLocked: true`).
11. **`POST /api/entertainment/tarot/draw` (повторно)** → ожидай `success: false`, `isTarotLocked: true`, та же карта и сообщение о правиле «1 карта в день».
12. **`POST /api/entertainment/tarot/reset`** → проверь, что `isTarotLocked: false`, `tarotCard: null`, а `lastManualResetAtUtc` заполнен.
13. **`POST /api/entertainment/dice/roll`** → проверь, что выпало число от `1` до `6` и оно сохраняется при следующем `GET /api/entertainment`.

#### Сценарий 4: Интеллектуальная лента новостей (`News`)
14. **`GET /api/news?forceRefresh=true`** → проверь, что подтянулись реальные статьи из RSS, категории `IT` и `Science` находятся в топе со скором ~`1.4–1.75`, а у каждой новости заполнены `explainReason` и `explainDetails`. Обрати внимание на флаг `isDegraded` (если все источники ответили — `false`; если какой-то ресурс недоступен в вашей сети — `true` со списком `failedSources`, но лента не падает!).
15. **`POST /api/news/feedback`** → скопируй `url`, `title` и `category` любой новости (например, `Tech`), отправь:
    ```json
    {
      "articleUrl": "https://...",
      "articleTitle": "...",
      "category": "Tech",
      "feedbackType": "Like"
    }
    ```
    → ожидай **`200 OK`**, `newCategoryWeight: 1.3`.
16. **`GET /api/news?forceRefresh=false`** → запрос отработает мгновенно (`isFromCache: true`), но статьи категории `Tech` уже сдвинутся вверх, а в `explainReason` появится счетчик `"позитивных оценок: 1"`.
17. **`POST /api/news/reset-adaptation`** → убедись, что вес `Tech` вернулся к `1.0`, а выбранные интересы `IT` и `Science` сохранили базовый вес `1.4`.

---

### Чеклист выполненного на ФАЗЕ 4:
- [x] Реализованы все 4 REST API контроллера (`ProfileController`, `HabitsController`, `EntertainmentController`, `NewsController`).
- [x] Обеспечена корректная привязка `DateOnly` из Query String и валидация границ периодов.
- [x] Настроена обработка ошибок и пограничных случаев (`400 Bad Request`, `404 Not Found`, `201 Created`, `204 No Content`).
- [x] Подготовлен и пройден полный сценарий сквозной проверки всех эндпоинтов в Swagger UI.

Скомпилировалось, все эндпоинты в Swagger UI проверены и работают корректно? Переходим к следующему шагу (ФАЗА 5: Создание Bento-Grid макета на HTML5 и продвинутом CSS3 с темной/светлой темой и анимациями)?

---

## You

Фаза 4 полностью завершена: все эндпоинты в Swagger UI протестированы, краевые случаи отработаны, контроллеры функционируют безупречно.

Переходим к **ФАЗЕ 5: Создание премиального Bento-Grid интерфейса (HTML5 + продвинутый CSS3)**.

Сейчас выступай в роли **Lead UI/UX Designer & Frontend Architect**. Я хочу получить интерфейс мирового уровня в стиле **Linear / Apple / Vercel**: выверенный, сочный, технологичный, без визуального мусора и аляповатости. В конце я запущу проект в браузере и готов прислать скриншоты для детального дизайн-ревью.

---

### ТРЕБОВАНИЯ К ДИЗАЙНУ И СТИЛЮ:

1. **Типографика и иконки (сторонние ресурсы):**
   - Подключи через CDN современный шрифт с отличным хинтингом: **Plus Jakarta Sans** или **Inter** (Google Fonts).
   - Подключи минималистичный пак иконок **Lucide Icons** (через CDN `lucide.dev` или `unpkg`), чтобы все элементы (календарь, огонь стрика, стрелки, кнопки лайков, настройки) выглядели ультрасовременно.

2. **Цветовая система и Две темы (Dark & Light):**
   - Реализуй бесшовное переключение тем через CSS-переменные (`:root` и `[data-theme="light"]`).
   - **Dark Theme (по умолчанию):** глубокий космический фон (slate/zinc `#090d16` или `#0b0f19`), плитки с мягким размытием (glassmorphism/frosted glass: `backdrop-filter: blur(16px)`), тонкие светящиеся границы `rgba(255, 255, 255, 0.08)`, неоновые акценты (индиго `#6366f1`, фиолетовый `#8b5cf6`, изумрудный `#10b981` для выполненных дел, янтарный `#f59e0b` для Таро).
   - **Light Theme:** дорогой чистый минимализм (фарфорово-серый фон `#f8fafc`, белоснежные карточки с мягкими рассеянными тенями `box-shadow: 0 10px 25px -5px rgba(0,0,0,0.05)`).
   - Плавный переход при смене темы (`transition: background-color 0.3s ease, color 0.3s ease`).

3. **Сетка Bento Grid (12 колонок, адаптивная):**
   - **Плитка 1 (Профиль & Астрология):** аватар/инициалы, имя, бейджи возраста (лет, месяцев, дней), знак зодиака с астро-стихией и кнопка вызова модального окна настроек интересов.
   - **Плитка 2 (Интерактивный календарь и Привычки):**
     - Мини-календарь (полоса дней недели или сетка месяца с подсветкой активности и выбором текущей даты).
     - Список привычек с прогресс-баром дня, чекбоксами с пружинной анимацией, счетчиком стриков (огонек 🔥) и кнопкой быстрого добавления привычки.
   - **Плитка 3 (Мистический уголок):**
     - Карточка ежедневной аффирмации и персонального гороскопа (с плашкой-дисклеймером «Entertainment Only»).
     - **Интерактивная карта Таро (3D CSS Flip):** рубашка карты с мистическим орнаментом, переворот карты на 180° с эффектом глубины (`perspective`, `transform-style: preserve-3d`).
     - **3D-Кубик D6:** визуальная грань кубика с точками и кнопкой броска.
   - **Плитка 4 (Smart News Feed & Explainable AI):**
     - Верхняя панель: статус источника (Live / Fallback / Error с кнопкой Retry), кнопка обновления и кнопка сброса адаптации весов.
     - Карточки новостей: изображение/категория, заголовок, источник, время, кнопка разворачивания бейджа "Почему эта новость показана мне" (Explainable AI), и кнопки быстрой реакции 👍 / 👎 с мгновенным микро-откликом.

4. **Микроанимации и Состояния (UI States):**
   - Кнопки с эффектом нажатия (`transform: scale(0.97)`), неоновые подсветки при наведении (`hover`).
   - **Skeletons / Shimmer-эффект:** красивые мерцающие скелетоны для новостей и привычек во время ожидания API (никаких скачков верстки).
   - **Empty States:** стильные пустые состояния с иконкой и поясняющим текстом (если привычек еще нет).
   - **Модальные окна (Dialog/Modal):** всплывающее окно редактирования профиля и создания новой привычки с размытием фона (backdrop-blur) и плавной анимацией появления.

---

### ЧТО НУЖНО СДЕЛАТЬ СЕЙЧАС:

1. Напиши полный, семантический **`wwwroot/index.html`** с доступной разметкой всех блоков Bento Grid и модалок.
2. Создай модульные и чистые CSS-файлы:
   - **`wwwroot/css/theme.css`** (все токены, цвета, переменные темной/светлой темы).
   - **`wwwroot/css/layout.css`** (Bento Grid, шапка, адаптивные медиа-запросы от 360px до 4K).
   - **`wwwroot/css/components.css`** (стили карточек, 3D flip Таро, кубик, скелетоны, анимации кнопок, модалки).
   *(Или объедини в один продуманный `wwwroot/css/style.css`, если это удобнее для поддержки).*
3. Код должен быть **100% полным, без сокращений, без `/* добавьте стили сюда */`**.
4. Напиши четкие инструкции: куда сохранить файлы в Visual Studio 2022 и как проверить верстку перед написанием клиентского JS (Фаза 6).

Жду первоклассный UI!

---

## AI Studio

Принимаю роль **Lead UI/UX Designer & Frontend Architect**. Мы уходим от шаблонных админок и строим высокоточный **Bento-Grid дашборд** в эстетике Linear / Vercel / Apple: глубокая пространственная иерархия, матовое стекло (`backdrop-filter: blur(16px)`), строгая сетка с `tabular-nums` для чисел, бесшовное переключение Dark/Light тем, честная 3D-геометрия для карты Таро и кубика D6.

Чтобы архитектура фронтенда оставалась поддерживаемой, разобьем стили на 3 логических слоя:
1. **`wwwroot/css/theme.css`** — дизайн-токены, цветовые палитры Dark/Light, типографика и фоновые градиенты.
2. **`wwwroot/css/layout.css`** — 12-колоночный Bento Grid, адаптивные брейкпоинты от `360px` до `4K` и каркас шапки.
3. **`wwwroot/css/components.css`** — стеклянные карточки, интерактивный календарь, пружинные чекбоксы, 3D Flip Таро (на CSS Grid без обрезания контента), настоящий 6-гранный 3D-кубик D6, скелетоны, модальные окна и тосты.

---

### Шаг 5.1. Создание стилевых слоев (`wwwroot/css/`)

В **Solution Explorer** нажимай ПКМ по папке `wwwroot/css` → **Add** → **New Item...** → **Style Sheet** (или введи имя файла) и создай 3 файла:

#### 1. `wwwroot/css/theme.css`
```css
/* ==========================================================================
   DESIGN TOKENS & THEME SYSTEM (Dark Default + Light Theme)
   ========================================================================== */

:root {
    color-scheme: dark;

    /* Typography */
    --font-sans: 'Plus Jakarta Sans', 'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
    --font-body: 'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;

    /* Core Surfaces (Deep Space Zinc/Slate) */
    --bg-canvas: #090d16;
    --bg-surface: rgba(17, 24, 39, 0.72);
    --bg-surface-solid: #111827;
    --bg-surface-elevated: rgba(30, 41, 59, 0.65);
    --bg-surface-hover: rgba(39, 51, 74, 0.72);
    --bg-inset: rgba(7, 10, 18, 0.62);

    /* Borders & Glass Sheen */
    --border-subtle: rgba(255, 255, 255, 0.08);
    --border-strong: rgba(255, 255, 255, 0.16);
    --border-accent: rgba(99, 102, 241, 0.45);
    --glass-highlight: inset 0 1px 0 0 rgba(255, 255, 255, 0.06);

    /* Text Hierarchy */
    --text-primary: #f1f5f9;
    --text-secondary: #94a3b8;
    --text-muted: #64748b;
    --text-on-accent: #ffffff;

    /* Brand & Semantic Accents */
    --accent-indigo: #6366f1;
    --accent-indigo-soft: rgba(99, 102, 241, 0.16);
    --accent-violet: #8b5cf6;
    --accent-violet-soft: rgba(139, 92, 246, 0.16);
    --accent-emerald: #10b981;
    --accent-emerald-soft: rgba(16, 185, 129, 0.16);
    --accent-amber: #f59e0b;
    --accent-amber-soft: rgba(245, 158, 11, 0.15);
    --accent-rose: #f43f5e;
    --accent-rose-soft: rgba(244, 63, 94, 0.15);
    --accent-cyan: #06b6d4;
    --accent-cyan-soft: rgba(6, 182, 212, 0.15);

    /* Shadows & Effects */
    --card-shadow: 0 12px 32px -8px rgba(0, 0, 0, 0.55), var(--glass-highlight);
    --card-shadow-hover: 0 20px 44px -10px rgba(0, 0, 0, 0.7), 0 0 0 1px rgba(99, 102, 241, 0.28), var(--glass-highlight);
    --modal-shadow: 0 24px 64px -12px rgba(0, 0, 0, 0.78);
    --backdrop-blur: blur(16px);

    /* Shimmer Skeleton */
    --skeleton-base: rgba(255, 255, 255, 0.05);
    --skeleton-shine: rgba(255, 255, 255, 0.12);

    /* Radii & Motion */
    --radius-xl: 24px;
    --radius-lg: 18px;
    --radius-md: 12px;
    --radius-sm: 8px;
    --radius-pill: 9999px;
    --transition-theme: background-color 0.3s ease, color 0.3s ease, border-color 0.3s ease, box-shadow 0.3s ease;
    --transition-fast: 0.18s cubic-bezier(0.22, 1, 0.36, 1);
    --transition-spring: 0.4s cubic-bezier(0.34, 1.56, 0.64, 1);

    /* 3D Dice Tokens */
    --dice-bg: linear-gradient(145deg, #1e293b, #0f172a);
    --dice-border: rgba(148, 163, 184, 0.25);
    --dice-pip: #f8fafc;
    --dice-pip-glow: 0 0 6px rgba(99, 102, 241, 0.8);
}

[data-theme="light"] {
    color-scheme: light;

    --bg-canvas: #f8fafc;
    --bg-surface: rgba(255, 255, 255, 0.88);
    --bg-surface-solid: #ffffff;
    --bg-surface-elevated: #f1f5f9;
    --bg-surface-hover: #e2e8f0;
    --bg-inset: #f1f5f9;

    --border-subtle: rgba(15, 23, 42, 0.08);
    --border-strong: rgba(15, 23, 42, 0.16);
    --border-accent: rgba(79, 70, 229, 0.35);
    --glass-highlight: inset 0 1px 0 0 rgba(255, 255, 255, 0.9);

    --text-primary: #0f172a;
    --text-secondary: #475569;
    --text-muted: #64748b;

    --accent-indigo: #4f46e5;
    --accent-indigo-soft: rgba(79, 70, 229, 0.1);
    --accent-violet: #7c3aed;
    --accent-violet-soft: rgba(124, 58, 237, 0.1);
    --accent-emerald: #059669;
    --accent-emerald-soft: rgba(5, 150, 105, 0.1);
    --accent-amber: #d97706;
    --accent-amber-soft: rgba(217, 119, 6, 0.11);
    --accent-rose: #e11d48;
    --accent-rose-soft: rgba(225, 29, 72, 0.1);
    --accent-cyan: #0891b2;
    --accent-cyan-soft: rgba(8, 145, 178, 0.1);

    --card-shadow: 0 10px 25px -5px rgba(15, 23, 42, 0.06), 0 2px 8px -2px rgba(15, 23, 42, 0.03);
    --card-shadow-hover: 0 18px 36px -8px rgba(15, 23, 42, 0.1), 0 0 0 1px rgba(79, 70, 229, 0.22);
    --modal-shadow: 0 24px 48px -12px rgba(15, 23, 42, 0.18);

    --skeleton-base: rgba(15, 23, 42, 0.06);
    --skeleton-shine: rgba(15, 23, 42, 0.12);

    --dice-bg: linear-gradient(145deg, #ffffff, #e2e8f0);
    --dice-border: rgba(15, 23, 42, 0.14);
    --dice-pip: #1e293b;
    --dice-pip-glow: none;
}

/* ==========================================================================
   BASE RESET & GLOBAL POLISH
   ========================================================================== */

*,
*::before,
*::after {
    box-sizing: border-box;
}

html {
    font-size: 16px;
    -webkit-font-smoothing: antialiased;
    -moz-osx-font-smoothing: grayscale;
    scroll-behavior: smooth;
}

body {
    margin: 0;
    min-height: 100vh;
    font-family: var(--font-body);
    color: var(--text-primary);
    background-color: var(--bg-canvas);
    line-height: 1.5;
    transition: var(--transition-theme);
    overflow-x: hidden;
    position: relative;
}

/* Ambient Mesh Glow Background (Linear / Vercel style) */
body::before,
body::after {
    content: '';
    position: fixed;
    z-index: -1;
    pointer-events: none;
    border-radius: 50%;
    filter: blur(120px);
    opacity: 0.42;
    transition: opacity 0.4s ease;
}

body::before {
    width: 560px;
    height: 560px;
    top: -180px;
    left: -120px;
    background: radial-gradient(circle, rgba(99, 102, 241, 0.35), transparent 70%);
}

body::after {
    width: 520px;
    height: 520px;
    bottom: -160px;
    right: -120px;
    background: radial-gradient(circle, rgba(139, 92, 246, 0.28), transparent 70%);
}

[data-theme="light"] body::before,
[data-theme="light"] body::after {
    opacity: 0.25;
}

h1, h2, h3, h4 {
    margin: 0;
    font-family: var(--font-sans);
    letter-spacing: -0.02em;
    color: var(--text-primary);
}

p {
    margin: 0;
}

button,
input,
textarea {
    font-family: inherit;
    color: inherit;
}

a {
    color: inherit;
    text-decoration: none;
}

/* Focus-visible Accessibility Ring */
:focus-visible {
    outline: 2px solid var(--accent-indigo);
    outline-offset: 2px;
}

/* Tabular Numbers for Alignment */
.tabular-nums {
    font-variant-numeric: tabular-nums;
}

/* Custom Subtle Scrollbars */
::-webkit-scrollbar {
    width: 8px;
    height: 8px;
}

::-webkit-scrollbar-track {
    background: transparent;
}

::-webkit-scrollbar-thumb {
    background: var(--border-strong);
    border-radius: 999px;
}

::-webkit-scrollbar-thumb:hover {
    background: var(--text-muted);
}

[hidden] {
    display: none !important;
}

@media (prefers-reduced-motion: reduce) {
    *,
    *::before,
    *::after {
        animation-duration: 0.01ms !important;
        animation-iteration-count: 1 !important;
        transition-duration: 0.01ms !important;
    }
}
```

#### 2. `wwwroot/css/layout.css`
```css
/* ==========================================================================
   APP SHELL, HEADER & 12-COLUMN BENTO GRID LAYOUT
   ========================================================================== */

.app-shell {
    max-width: 1460px;
    margin: 0 auto;
    padding: 20px 24px 40px;
    display: flex;
    flex-direction: column;
    gap: 20px;
}

/* Sticky Glass Topbar */
.topbar {
    position: sticky;
    top: 12px;
    z-index: 40;
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 16px;
    padding: 12px 18px;
    background: var(--bg-surface);
    -webkit-backdrop-filter: var(--backdrop-blur);
    backdrop-filter: var(--backdrop-blur);
    border: 1px solid var(--border-subtle);
    border-radius: var(--radius-lg);
    box-shadow: var(--card-shadow);
    transition: var(--transition-theme);
}

.topbar-brand {
    display: flex;
    align-items: center;
    gap: 12px;
    min-width: 0;
}

.brand-mark {
    width: 38px;
    height: 38px;
    border-radius: 11px;
    display: grid;
    place-items: center;
    background: linear-gradient(135deg, var(--accent-indigo), var(--accent-violet));
    color: #fff;
    box-shadow: 0 6px 16px rgba(99, 102, 241, 0.35);
    flex-shrink: 0;
}

.brand-title-wrap {
    display: flex;
    flex-direction: column;
    min-width: 0;
}

.brand-title {
    font-size: 1.05rem;
    font-weight: 700;
    line-height: 1.2;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}

.brand-subtitle {
    font-size: 0.78rem;
    color: var(--text-secondary);
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}

.topbar-actions {
    display: flex;
    align-items: center;
    gap: 10px;
    flex-shrink: 0;
}

/* 12-Column Responsive Bento Grid */
.bento-grid {
    display: grid;
    grid-template-columns: repeat(12, minmax(0, 1fr));
    gap: 18px;
    align-items: stretch;
}

.bento-tile--profile {
    grid-column: span 4;
}

.bento-tile--habits {
    grid-column: span 8;
}

.bento-tile--mystic {
    grid-column: span 5;
}

.bento-tile--news {
    grid-column: span 7;
}

/* Inner Split Layouts */
.habits-workspace {
    display: grid;
    grid-template-columns: minmax(250px, 290px) minmax(0, 1fr);
    gap: 18px;
    flex: 1;
}

.mystic-interactive-grid {
    display: grid;
    grid-template-columns: minmax(0, 1.35fr) minmax(0, 1fr);
    gap: 14px;
}

.app-footer {
    display: flex;
    align-items: center;
    justify-content: space-between;
    flex-wrap: wrap;
    gap: 12px;
    padding: 8px 6px 0;
    font-size: 0.8rem;
    color: var(--text-muted);
}

.footer-links {
    display: flex;
    align-items: center;
    gap: 16px;
}

.footer-link {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    color: var(--text-secondary);
    transition: color var(--transition-fast);
}

.footer-link:hover {
    color: var(--accent-indigo);
}

/* ==========================================================================
   RESPONSIVE BREAKPOINTS (Tablet, Mobile, 360px+)
   ========================================================================== */

@media (max-width: 1180px) {
    .bento-tile--profile {
        grid-column: span 5;
    }

    .bento-tile--habits {
        grid-column: span 7;
    }

    .habits-workspace {
        grid-template-columns: 1fr;
    }

    .bento-tile--mystic {
        grid-column: span 5;
    }

    .bento-tile--news {
        grid-column: span 7;
    }
}

@media (max-width: 960px) {
    .bento-tile--profile,
    .bento-tile--habits,
    .bento-tile--mystic,
    .bento-tile--news {
        grid-column: span 12;
    }

    .habits-workspace {
        grid-template-columns: minmax(240px, 290px) minmax(0, 1fr);
    }
}

@media (max-width: 720px) {
    .app-shell {
        padding: 12px 12px 28px;
        gap: 14px;
    }

    .topbar {
        top: 8px;
        padding: 10px 12px;
    }

    .brand-subtitle {
        display: none;
    }

    .bento-grid {
        gap: 14px;
    }

    .habits-workspace {
        grid-template-columns: 1fr;
    }

    .mystic-interactive-grid {
        grid-template-columns: 1fr;
    }
}

@media (max-width: 420px) {
    .topbar-actions .btn-label-hide-xs {
        display: none;
    }
}
```

#### 3. `wwwroot/css/components.css`
```css
/* ==========================================================================
   BENTO CARDS, WIDGETS, 3D ANIMATIONS, SKELETONS & MODALS
   ========================================================================== */

/* Bento Card Base */
.bento-card {
    min-width: 0;
    display: flex;
    flex-direction: column;
    gap: 16px;
    padding: 20px;
    background: var(--bg-surface);
    -webkit-backdrop-filter: var(--backdrop-blur);
    backdrop-filter: var(--backdrop-blur);
    border: 1px solid var(--border-subtle);
    border-radius: var(--radius-xl);
    box-shadow: var(--card-shadow);
    transition: var(--transition-theme), transform var(--transition-fast);
}

.bento-card:hover {
    border-color: var(--border-strong);
    box-shadow: var(--card-shadow-hover);
}

.card-header {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    flex-wrap: wrap;
}

.card-title-group {
    display: flex;
    align-items: center;
    gap: 10px;
    min-width: 0;
}

.card-icon-badge {
    width: 34px;
    height: 34px;
    border-radius: 10px;
    display: grid;
    place-items: center;
    background: var(--accent-indigo-soft);
    color: var(--accent-indigo);
    flex-shrink: 0;
}

.card-icon-badge--emerald {
    background: var(--accent-emerald-soft);
    color: var(--accent-emerald);
}

.card-icon-badge--amber {
    background: var(--accent-amber-soft);
    color: var(--accent-amber);
}

.card-icon-badge--violet {
    background: var(--accent-violet-soft);
    color: var(--accent-violet);
}

.card-title {
    font-size: 1rem;
    font-weight: 700;
}

.card-subtitle {
    font-size: 0.78rem;
    color: var(--text-secondary);
}

.card-actions {
    display: flex;
    align-items: center;
    gap: 8px;
    flex-wrap: wrap;
}

/* ==========================================================================
   BUTTONS & BADGES
   ========================================================================== */

.btn {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    gap: 7px;
    padding: 8px 14px;
    font-size: 0.84rem;
    font-weight: 600;
    border-radius: var(--radius-md);
    border: 1px solid transparent;
    cursor: pointer;
    user-select: none;
    transition: transform var(--transition-fast), background-color var(--transition-fast), border-color var(--transition-fast), box-shadow var(--transition-fast), color var(--transition-fast);
}

.btn:active:not(:disabled) {
    transform: scale(0.97);
}

.btn:disabled {
    opacity: 0.52;
    cursor: not-allowed;
}

.btn-primary {
    background: linear-gradient(135deg, var(--accent-indigo), var(--accent-violet));
    color: var(--text-on-accent);
    box-shadow: 0 4px 14px rgba(99, 102, 241, 0.35);
}

.btn-primary:hover:not(:disabled) {
    box-shadow: 0 6px 20px rgba(99, 102, 241, 0.5);
    filter: brightness(1.06);
}

.btn-secondary {
    background: var(--bg-surface-elevated);
    border-color: var(--border-subtle);
    color: var(--text-primary);
}

.btn-secondary:hover:not(:disabled) {
    background: var(--bg-surface-hover);
    border-color: var(--border-strong);
}

.btn-ghost {
    background: transparent;
    color: var(--text-secondary);
    padding: 7px 10px;
}

.btn-ghost:hover:not(:disabled) {
    background: var(--bg-surface-elevated);
    color: var(--text-primary);
}

.btn-danger-ghost {
    background: transparent;
    color: var(--text-muted);
    padding: 6px;
    border-radius: var(--radius-sm);
}

.btn-danger-ghost:hover:not(:disabled) {
    background: var(--accent-rose-soft);
    color: var(--accent-rose);
}

.btn-icon {
    width: 36px;
    height: 36px;
    padding: 0;
    border-radius: var(--radius-md);
}

.btn-sm {
    padding: 6px 11px;
    font-size: 0.78rem;
    border-radius: 9px;
}

.pill {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    padding: 4px 10px;
    font-size: 0.75rem;
    font-weight: 600;
    border-radius: var(--radius-pill);
    border: 1px solid var(--border-subtle);
    background: var(--bg-inset);
    color: var(--text-secondary);
}

.pill--live {
    background: var(--accent-emerald-soft);
    border-color: rgba(16, 185, 129, 0.32);
    color: var(--accent-emerald);
}

.pill--warn {
    background: var(--accent-amber-soft);
    border-color: rgba(245, 158, 11, 0.35);
    color: var(--accent-amber);
}

.pill--error {
    background: var(--accent-rose-soft);
    border-color: rgba(244, 63, 94, 0.35);
    color: var(--accent-rose);
}

.pill--indigo {
    background: var(--accent-indigo-soft);
    border-color: rgba(99, 102, 241, 0.3);
    color: var(--accent-indigo);
}

.status-dot {
    width: 7px;
    height: 7px;
    border-radius: 50%;
    background: currentColor;
    box-shadow: 0 0 8px currentColor;
}

/* Theme Toggle Icon Swap */
.icon-sun { display: none; }
.icon-moon { display: inline-flex; }
[data-theme="light"] .icon-sun { display: inline-flex; }
[data-theme="light"] .icon-moon { display: none; }

/* ==========================================================================
   TILE 1: PROFILE & ASTRO WIDGET
   ========================================================================== */

.profile-hero {
    display: flex;
    align-items: center;
    gap: 14px;
}

.profile-avatar {
    width: 54px;
    height: 54px;
    border-radius: 16px;
    display: grid;
    place-items: center;
    font-family: var(--font-sans);
    font-size: 1.25rem;
    font-weight: 700;
    color: #fff;
    background: linear-gradient(135deg, #6366f1, #a855f7);
    box-shadow: 0 8px 20px rgba(99, 102, 241, 0.32);
    flex-shrink: 0;
}

.profile-identity {
    min-width: 0;
    flex: 1;
}

.profile-name {
    font-size: 1.15rem;
    font-weight: 700;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}

.profile-meta {
    font-size: 0.82rem;
    color: var(--text-secondary);
    margin-top: 2px;
}

.age-kpi-grid {
    display: grid;
    grid-template-columns: repeat(3, minmax(0, 1fr));
    gap: 10px;
}

.age-kpi-box {
    padding: 10px 8px;
    border-radius: var(--radius-md);
    background: var(--bg-inset);
    border: 1px solid var(--border-subtle);
    text-align: center;
}

.age-kpi-value {
    display: block;
    font-family: var(--font-sans);
    font-size: 1.25rem;
    font-weight: 700;
    color: var(--text-primary);
}

.age-kpi-label {
    display: block;
    font-size: 0.72rem;
    color: var(--text-muted);
    margin-top: 2px;
}

.zodiac-banner {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    padding: 12px 14px;
    border-radius: var(--radius-lg);
    background: linear-gradient(135deg, var(--accent-indigo-soft), var(--accent-violet-soft));
    border: 1px solid var(--border-accent);
}

.zodiac-left {
    display: flex;
    align-items: center;
    gap: 10px;
}

.zodiac-symbol {
    width: 38px;
    height: 38px;
    border-radius: 11px;
    display: grid;
    place-items: center;
    font-size: 1.35rem;
    background: var(--bg-surface-solid);
    border: 1px solid var(--border-subtle);
}

.zodiac-name {
    font-weight: 700;
    font-size: 0.94rem;
}

.zodiac-sub {
    font-size: 0.76rem;
    color: var(--text-secondary);
}

.interests-section-title {
    font-size: 0.76rem;
    font-weight: 600;
    text-transform: uppercase;
    letter-spacing: 0.06em;
    color: var(--text-muted);
    margin-bottom: 8px;
}

.interest-tags {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
}

.interest-tag {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    padding: 5px 11px;
    font-size: 0.8rem;
    font-weight: 500;
    border-radius: var(--radius-pill);
    background: var(--bg-surface-elevated);
    border: 1px solid var(--border-subtle);
    color: var(--text-primary);
}

/* ==========================================================================
   TILE 2: INTERACTIVE CALENDAR & HABIT TRACKER
   ========================================================================== */

.calendar-panel {
    display: flex;
    flex-direction: column;
    gap: 12px;
    padding: 14px;
    border-radius: var(--radius-lg);
    background: var(--bg-inset);
    border: 1px solid var(--border-subtle);
}

.calendar-header {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 8px;
}

.calendar-month-label {
    font-family: var(--font-sans);
    font-size: 0.9rem;
    font-weight: 700;
    text-transform: capitalize;
}

.calendar-nav {
    display: flex;
    align-items: center;
    gap: 4px;
}

.calendar-weekdays {
    display: grid;
    grid-template-columns: repeat(7, minmax(0, 1fr));
    gap: 4px;
    text-align: center;
    font-size: 0.7rem;
    font-weight: 600;
    color: var(--text-muted);
}

.calendar-grid {
    display: grid;
    grid-template-columns: repeat(7, minmax(0, 1fr));
    gap: 4px;
}

.cal-day {
    position: relative;
    aspect-ratio: 1;
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    gap: 2px;
    border: 1px solid transparent;
    border-radius: 10px;
    background: transparent;
    font-size: 0.8rem;
    font-weight: 500;
    color: var(--text-primary);
    cursor: pointer;
    transition: background-color var(--transition-fast), border-color var(--transition-fast), transform var(--transition-fast);
}

.cal-day:hover:not(:disabled) {
    background: var(--bg-surface-hover);
}

.cal-day--outside {
    color: var(--text-muted);
    opacity: 0.45;
}

.cal-day--today {
    border-color: var(--accent-indigo);
    color: var(--accent-indigo);
    font-weight: 700;
}

.cal-day--selected {
    background: linear-gradient(135deg, var(--accent-indigo), var(--accent-violet)) !important;
    color: #fff !important;
    font-weight: 700;
    box-shadow: 0 4px 12px rgba(99, 102, 241, 0.35);
}

.cal-day-dot {
    width: 5px;
    height: 5px;
    border-radius: 50%;
    background: var(--accent-emerald);
}

.cal-day--selected .cal-day-dot {
    background: #ffffff;
}

/* Habits Panel */
.habits-panel {
    display: flex;
    flex-direction: column;
    gap: 12px;
    min-width: 0;
}

.habits-progress-wrap {
    display: flex;
    flex-direction: column;
    gap: 8px;
    padding: 12px 14px;
    border-radius: var(--radius-md);
    background: var(--bg-inset);
    border: 1px solid var(--border-subtle);
}

.habits-progress-meta {
    display: flex;
    align-items: center;
    justify-content: space-between;
    font-size: 0.82rem;
    font-weight: 600;
}

.progress-track {
    height: 8px;
    width: 100%;
    border-radius: var(--radius-pill);
    background: var(--bg-surface-elevated);
    overflow: hidden;
}

.progress-fill {
    height: 100%;
    width: 0%;
    border-radius: var(--radius-pill);
    background: linear-gradient(90deg, var(--accent-indigo), var(--accent-emerald));
    transition: width 0.5s cubic-bezier(0.22, 1, 0.36, 1);
}

.habits-list {
    display: flex;
    flex-direction: column;
    gap: 8px;
    max-height: 280px;
    overflow-y: auto;
    padding-right: 4px;
}

.habit-item {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    padding: 11px 13px;
    border-radius: var(--radius-md);
    background: var(--bg-surface-elevated);
    border: 1px solid var(--border-subtle);
    transition: background-color var(--transition-fast), border-color var(--transition-fast), transform var(--transition-fast);
}

.habit-item:hover {
    border-color: var(--border-strong);
    background: var(--bg-surface-hover);
}

.habit-item.is-completed {
    border-color: rgba(16, 185, 129, 0.28);
    background: linear-gradient(90deg, var(--accent-emerald-soft), var(--bg-surface-elevated));
}

.habit-main {
    display: flex;
    align-items: center;
    gap: 11px;
    min-width: 0;
    flex: 1;
}

/* Spring Checkbox */
.habit-checkbox {
    position: relative;
    width: 24px;
    height: 24px;
    border-radius: 8px;
    border: 2px solid var(--border-strong);
    background: var(--bg-inset);
    display: grid;
    place-items: center;
    cursor: pointer;
    flex-shrink: 0;
    color: transparent;
    transition: background-color var(--transition-fast), border-color var(--transition-fast), transform var(--transition-spring);
}

.habit-checkbox:hover {
    border-color: var(--accent-emerald);
}

.habit-item.is-completed .habit-checkbox {
    background: var(--accent-emerald);
    border-color: var(--accent-emerald);
    color: #fff;
    transform: scale(1.06);
}

.habit-icon-pill {
    width: 30px;
    height: 30px;
    border-radius: 9px;
    display: grid;
    place-items: center;
    font-size: 0.95rem;
    flex-shrink: 0;
    border: 1px solid var(--border-subtle);
    background: var(--bg-inset);
}

.habit-text {
    min-width: 0;
    flex: 1;
}

.habit-title {
    font-size: 0.9rem;
    font-weight: 600;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
    transition: color var(--transition-fast);
}

.habit-item.is-completed .habit-title {
    color: var(--text-secondary);
    text-decoration: line-through;
    text-decoration-color: rgba(16, 185, 129, 0.6);
}

.habit-desc {
    font-size: 0.75rem;
    color: var(--text-muted);
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}

.habit-meta-actions {
    display: flex;
    align-items: center;
    gap: 8px;
    flex-shrink: 0;
}

.streak-badge {
    display: inline-flex;
    align-items: center;
    gap: 4px;
    padding: 3px 9px;
    border-radius: var(--radius-pill);
    font-size: 0.76rem;
    font-weight: 700;
    background: var(--accent-amber-soft);
    color: var(--accent-amber);
}

/* ==========================================================================
   TILE 3: MYSTIC CORNER (Affirmation, Horoscope, 3D Tarot, 3D Dice D6)
   ========================================================================== */

.mystic-stack {
    display: flex;
    flex-direction: column;
    gap: 12px;
}

.affirmation-box,
.horoscope-box {
    padding: 14px 16px;
    border-radius: var(--radius-lg);
    background: var(--bg-inset);
    border: 1px solid var(--border-subtle);
}

.affirmation-box {
    border-left: 3px solid var(--accent-violet);
}

.horoscope-box {
    border-left: 3px solid var(--accent-indigo);
}

.mystic-box-label {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 8px;
    font-size: 0.74rem;
    font-weight: 700;
    text-transform: uppercase;
    letter-spacing: 0.05em;
    color: var(--text-muted);
    margin-bottom: 6px;
}

.affirmation-quote {
    font-size: 0.94rem;
    font-weight: 600;
    line-height: 1.45;
    color: var(--text-primary);
}

.horoscope-text {
    font-size: 0.85rem;
    line-height: 1.5;
    color: var(--text-secondary);
}

/* 3D Tarot Flip Card (CSS Grid Overlap — Auto Height Safe) */
.tarot-scene {
    perspective: 1200px;
}

.tarot-card {
    display: grid;
    grid-template-columns: minmax(0, 1fr);
    transform-style: preserve-3d;
    transition: transform 0.75s cubic-bezier(0.22, 1, 0.36, 1);
    min-height: 250px;
}

.tarot-card.is-flipped {
    transform: rotateY(180deg);
}

.tarot-face {
    grid-area: 1 / 1;
    -webkit-backface-visibility: hidden;
    backface-visibility: hidden;
    border-radius: var(--radius-lg);
    padding: 16px;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
    gap: 12px;
}

.tarot-face--back {
    background: radial-gradient(circle at 50% 25%, rgba(245, 158, 11, 0.16), transparent 65%),
                linear-gradient(155deg, rgba(30, 27, 75, 0.92), rgba(15, 23, 42, 0.96));
    border: 1px solid rgba(245, 158, 11, 0.35);
    color: #fef3c7;
    align-items: center;
    text-align: center;
    box-shadow: inset 0 0 0 6px rgba(245, 158, 11, 0.08);
}

[data-theme="light"] .tarot-face--back {
    background: radial-gradient(circle at 50% 25%, rgba(245, 158, 11, 0.2), transparent 65%),
                linear-gradient(155deg, #312e81, #1e1b4b);
}

.tarot-ornament {
    width: 64px;
    height: 64px;
    border-radius: 50%;
    display: grid;
    place-items: center;
    border: 1px dashed rgba(245, 158, 11, 0.55);
    background: rgba(245, 158, 11, 0.1);
    color: #fbbf24;
    font-size: 1.8rem;
}

.tarot-face--front {
    transform: rotateY(180deg);
    background: radial-gradient(circle at top right, var(--accent-amber-soft), transparent 60%), var(--bg-inset);
    border: 1px solid rgba(245, 158, 11, 0.38);
}

.tarot-front-top {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 8px;
}

.tarot-arcana-num {
    font-size: 0.72rem;
    font-weight: 700;
    color: var(--accent-amber);
    text-transform: uppercase;
    letter-spacing: 0.05em;
}

.tarot-card-head {
    display: flex;
    align-items: center;
    gap: 10px;
}

.tarot-card-symbol {
    font-size: 1.75rem;
    line-height: 1;
}

.tarot-card-name {
    font-size: 1rem;
    font-weight: 700;
}

.tarot-card-keywords {
    font-size: 0.74rem;
    color: var(--accent-amber);
    font-weight: 600;
}

.tarot-card-meaning {
    font-size: 0.81rem;
    color: var(--text-secondary);
    line-height: 1.45;
}

.tarot-card-advice {
    font-size: 0.78rem;
    padding: 8px 10px;
    border-radius: var(--radius-sm);
    background: var(--bg-surface-elevated);
    color: var(--text-primary);
}

/* 3D Virtual Dice D6 */
.dice-panel {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    padding: 16px;
    border-radius: var(--radius-lg);
    background: var(--bg-inset);
    border: 1px solid var(--border-subtle);
    text-align: center;
}

.dice-stage {
    width: 90px;
    height: 90px;
    display: grid;
    place-items: center;
    perspective: 500px;
}

.dice-tilt {
    transform-style: preserve-3d;
    transform: rotateX(-14deg) rotateY(18deg);
}

.dice-cube {
    --half: 30px;
    position: relative;
    width: 60px;
    height: 60px;
    transform-style: preserve-3d;
    transition: transform 0.85s cubic-bezier(0.22, 1, 0.36, 1);
}

.dice-cube.is-rolling {
    animation: diceSpin 0.65s linear infinite;
}

@keyframes diceSpin {
    0% { transform: rotateX(0deg) rotateY(0deg) rotateZ(0deg); }
    100% { transform: rotateX(360deg) rotateY(540deg) rotateZ(180deg); }
}

.dice-cube[data-value="1"] { transform: rotateX(0deg) rotateY(0deg); }
.dice-cube[data-value="2"] { transform: rotateY(-90deg); }
.dice-cube[data-value="3"] { transform: rotateX(-90deg); }
.dice-cube[data-value="4"] { transform: rotateX(90deg); }
.dice-cube[data-value="5"] { transform: rotateY(90deg); }
.dice-cube[data-value="6"] { transform: rotateY(180deg); }

.dice-face {
    position: absolute;
    inset: 0;
    border-radius: 12px;
    background: var(--dice-bg);
    border: 1px solid var(--dice-border);
    box-shadow: inset 0 0 10px rgba(0, 0, 0, 0.16);
    padding: 9px;
    display: grid;
    grid-template-columns: repeat(3, 1fr);
    grid-template-rows: repeat(3, 1fr);
    place-items: center;
}

.dice-face--1 { transform: rotateY(0deg) translateZ(var(--half)); }
.dice-face--2 { transform: rotateY(90deg) translateZ(var(--half)); }
.dice-face--3 { transform: rotateX(90deg) translateZ(var(--half)); }
.dice-face--4 { transform: rotateX(-90deg) translateZ(var(--half)); }
.dice-face--5 { transform: rotateY(-90deg) translateZ(var(--half)); }
.dice-face--6 { transform: rotateY(180deg) translateZ(var(--half)); }

.pip {
    width: 9px;
    height: 9px;
    border-radius: 50%;
    background: var(--dice-pip);
    box-shadow: var(--dice-pip-glow);
}

/* Pip Positions on 3x3 Grid */
.pip--c { grid-area: 2 / 2; }
.pip--tl { grid-area: 1 / 1; }
.pip--tr { grid-area: 1 / 3; }
.pip--ml { grid-area: 2 / 1; }
.pip--mr { grid-area: 2 / 3; }
.pip--bl { grid-area: 3 / 1; }
.pip--br { grid-area: 3 / 3; }

.dice-interpretation {
    font-size: 0.78rem;
    color: var(--text-secondary);
    line-height: 1.4;
    min-height: 2.2em;
}

/* ==========================================================================
   TILE 4: SMART NEWS FEED & EXPLAINABLE AI
   ========================================================================== */

.news-alert-banner {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    padding: 10px 14px;
    border-radius: var(--radius-md);
    background: var(--accent-amber-soft);
    border: 1px solid rgba(245, 158, 11, 0.35);
    color: var(--text-primary);
    font-size: 0.82rem;
}

.news-alert-banner.is-error {
    background: var(--accent-rose-soft);
    border-color: rgba(244, 63, 94, 0.35);
}

.news-alert-info {
    display: flex;
    align-items: center;
    gap: 8px;
}

.news-list {
    display: flex;
    flex-direction: column;
    gap: 12px;
    max-height: 540px;
    overflow-y: auto;
    padding-right: 4px;
}

.news-card {
    display: flex;
    flex-direction: column;
    gap: 10px;
    padding: 15px 16px;
    border-radius: var(--radius-lg);
    background: var(--bg-inset);
    border: 1px solid var(--border-subtle);
    transition: border-color var(--transition-fast), background-color var(--transition-fast), transform var(--transition-fast);
}

.news-card:hover {
    border-color: var(--border-strong);
    background: var(--bg-surface-elevated);
}

.news-card-top {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 8px;
    flex-wrap: wrap;
}

.news-meta-left {
    display: flex;
    align-items: center;
    gap: 8px;
    flex-wrap: wrap;
    font-size: 0.76rem;
    color: var(--text-muted);
}

.news-source {
    font-weight: 600;
    color: var(--text-secondary);
}

.news-score-pill {
    font-size: 0.72rem;
    font-weight: 700;
    padding: 3px 8px;
    border-radius: var(--radius-pill);
    background: var(--accent-indigo-soft);
    color: var(--accent-indigo);
}

.news-title-link {
    font-family: var(--font-sans);
    font-size: 0.98rem;
    font-weight: 700;
    line-height: 1.38;
    color: var(--text-primary);
    transition: color var(--transition-fast);
}

.news-title-link:hover {
    color: var(--accent-indigo);
}

.news-summary {
    font-size: 0.84rem;
    color: var(--text-secondary);
    line-height: 1.48;
    display: -webkit-box;
    -webkit-line-clamp: 2;
    line-clamp: 2;
    -webkit-box-orient: vertical;
    overflow: hidden;
}

.news-card-footer {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 10px;
    flex-wrap: wrap;
    padding-top: 4px;
}

.explain-toggle-btn {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    padding: 5px 10px;
    border-radius: var(--radius-pill);
    background: var(--bg-surface-elevated);
    border: 1px solid var(--border-subtle);
    color: var(--text-secondary);
    font-size: 0.76rem;
    font-weight: 600;
    cursor: pointer;
    transition: border-color var(--transition-fast), color var(--transition-fast), background-color var(--transition-fast);
}

.explain-toggle-btn:hover,
.explain-toggle-btn[aria-expanded="true"] {
    border-color: var(--border-accent);
    color: var(--accent-indigo);
    background: var(--accent-indigo-soft);
}

.explain-drawer {
    padding: 10px 12px;
    border-radius: var(--radius-md);
    background: var(--bg-surface-elevated);
    border: 1px dashed var(--border-accent);
    font-size: 0.8rem;
    color: var(--text-secondary);
    display: flex;
    flex-direction: column;
    gap: 6px;
}

.explain-metrics {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
    font-size: 0.74rem;
    color: var(--text-muted);
}

.feedback-group {
    display: flex;
    align-items: center;
    gap: 6px;
}

.feedback-btn {
    display: inline-flex;
    align-items: center;
    gap: 5px;
    padding: 5px 10px;
    border-radius: var(--radius-sm);
    background: var(--bg-surface-elevated);
    border: 1px solid var(--border-subtle);
    color: var(--text-secondary);
    font-size: 0.76rem;
    font-weight: 600;
    cursor: pointer;
    transition: transform var(--transition-fast), background-color var(--transition-fast), color var(--transition-fast), border-color var(--transition-fast);
}

.feedback-btn:active {
    transform: scale(0.94);
}

.feedback-btn--like:hover,
.feedback-btn--like.is-active {
    background: var(--accent-emerald-soft);
    border-color: rgba(16, 185, 129, 0.45);
    color: var(--accent-emerald);
}

.feedback-btn--dislike:hover,
.feedback-btn--dislike.is-active {
    background: var(--accent-rose-soft);
    border-color: rgba(244, 63, 94, 0.45);
    color: var(--accent-rose);
}

/* ==========================================================================
   SKELETONS (SHIMMER), EMPTY STATES & ERROR STATES
   ========================================================================== */

.skeleton-stack {
    display: flex;
    flex-direction: column;
    gap: 10px;
}

.skeleton-card {
    padding: 14px;
    border-radius: var(--radius-md);
    background: var(--bg-inset);
    border: 1px solid var(--border-subtle);
    display: flex;
    flex-direction: column;
    gap: 10px;
}

.skeleton-line {
    height: 12px;
    border-radius: 6px;
    background: linear-gradient(
        90deg,
        var(--skeleton-base) 25%,
        var(--skeleton-shine) 50%,
        var(--skeleton-base) 75%
    );
    background-size: 200% 100%;
    animation: shimmer 1.4s infinite linear;
}

.skeleton-line--short { width: 35%; height: 10px; }
.skeleton-line--title { width: 78%; height: 15px; }
.skeleton-line--full { width: 100%; }

@keyframes shimmer {
    0% { background-position: 200% 0; }
    100% { background-position: -200% 0; }
}

.empty-state {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    text-align: center;
    gap: 10px;
    padding: 28px 18px;
    border-radius: var(--radius-lg);
    border: 1px dashed var(--border-strong);
    background: var(--bg-inset);
}

.empty-state-icon {
    width: 44px;
    height: 44px;
    border-radius: 12px;
    display: grid;
    place-items: center;
    background: var(--accent-indigo-soft);
    color: var(--accent-indigo);
}

.empty-state-title {
    font-size: 0.94rem;
    font-weight: 700;
}

.empty-state-desc {
    font-size: 0.82rem;
    color: var(--text-secondary);
    max-width: 320px;
}

/* ==========================================================================
   MODALS & TOAST NOTIFICATIONS
   ========================================================================== */

.modal-overlay {
    position: fixed;
    inset: 0;
    z-index: 100;
    display: grid;
    place-items: center;
    padding: 16px;
    background: rgba(2, 6, 23, 0.65);
    -webkit-backdrop-filter: blur(8px);
    backdrop-filter: blur(8px);
    opacity: 0;
    visibility: hidden;
    pointer-events: none;
    transition: opacity 0.22s ease, visibility 0.22s ease;
}

.modal-overlay.is-open {
    opacity: 1;
    visibility: visible;
    pointer-events: auto;
}

.modal-panel {
    width: 100%;
    max-width: 500px;
    max-height: 90vh;
    overflow-y: auto;
    padding: 22px;
    border-radius: var(--radius-xl);
    background: var(--bg-surface-solid);
    border: 1px solid var(--border-strong);
    box-shadow: var(--modal-shadow);
    display: flex;
    flex-direction: column;
    gap: 18px;
    transform: translateY(10px) scale(0.97);
    transition: transform 0.24s cubic-bezier(0.22, 1, 0.36, 1);
}

.modal-overlay.is-open .modal-panel {
    transform: translateY(0) scale(1);
}

.modal-header {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
}

.modal-title {
    font-size: 1.1rem;
    font-weight: 700;
}

.form-group {
    display: flex;
    flex-direction: column;
    gap: 6px;
}

.form-label {
    font-size: 0.82rem;
    font-weight: 600;
    color: var(--text-secondary);
}

.form-control {
    width: 100%;
    padding: 10px 12px;
    border-radius: var(--radius-md);
    border: 1px solid var(--border-strong);
    background: var(--bg-inset);
    font-size: 0.9rem;
    color: var(--text-primary);
    transition: border-color var(--transition-fast), box-shadow var(--transition-fast);
}

.form-control:focus {
    outline: none;
    border-color: var(--accent-indigo);
    box-shadow: 0 0 0 3px var(--accent-indigo-soft);
}

.form-error {
    font-size: 0.8rem;
    color: var(--accent-rose);
    background: var(--accent-rose-soft);
    padding: 8px 12px;
    border-radius: var(--radius-sm);
}

.chip-picker {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
}

.chip-option {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    padding: 7px 12px;
    border-radius: var(--radius-pill);
    border: 1px solid var(--border-strong);
    background: var(--bg-inset);
    font-size: 0.82rem;
    font-weight: 500;
    cursor: pointer;
    transition: all var(--transition-fast);
}

.chip-option.is-selected {
    background: var(--accent-indigo-soft);
    border-color: var(--accent-indigo);
    color: var(--accent-indigo);
    font-weight: 600;
}

.color-swatches {
    display: flex;
    flex-wrap: wrap;
    gap: 10px;
}

.color-swatch {
    width: 28px;
    height: 28px;
    border-radius: 50%;
    border: 2px solid transparent;
    cursor: pointer;
    transition: transform var(--transition-fast), box-shadow var(--transition-fast);
}

.color-swatch.is-selected {
    transform: scale(1.15);
    box-shadow: 0 0 0 2px var(--bg-surface-solid), 0 0 0 4px var(--text-primary);
}

.modal-footer {
    display: flex;
    align-items: center;
    justify-content: flex-end;
    gap: 10px;
    padding-top: 6px;
}

/* Recommendation Weights List */
.weights-list {
    display: flex;
    flex-direction: column;
    gap: 12px;
}

.weight-row {
    display: flex;
    flex-direction: column;
    gap: 6px;
}

.weight-row-top {
    display: flex;
    align-items: center;
    justify-content: space-between;
    font-size: 0.84rem;
    font-weight: 600;
}

.weight-bar-track {
    height: 8px;
    border-radius: var(--radius-pill);
    background: var(--bg-inset);
    overflow: hidden;
}

.weight-bar-fill {
    height: 100%;
    border-radius: var(--radius-pill);
    background: linear-gradient(90deg, var(--accent-indigo), var(--accent-violet));
    transition: width 0.35s ease;
}

/* Toast Container */
.toast-container {
    position: fixed;
    bottom: 20px;
    right: 20px;
    z-index: 150;
    display: flex;
    flex-direction: column;
    gap: 10px;
    max-width: 340px;
    pointer-events: none;
}

.toast {
    pointer-events: auto;
    display: flex;
    align-items: center;
    gap: 10px;
    padding: 12px 15px;
    border-radius: var(--radius-md);
    background: var(--bg-surface-solid);
    border: 1px solid var(--border-strong);
    box-shadow: var(--modal-shadow);
    font-size: 0.84rem;
    font-weight: 500;
    animation: toastIn 0.25s cubic-bezier(0.22, 1, 0.36, 1);
}

.toast--success { border-left: 3px solid var(--accent-emerald); }
.toast--error { border-left: 3px solid var(--accent-rose); }
.toast--info { border-left: 3px solid var(--accent-indigo); }

@keyframes toastIn {
    from { opacity: 0; transform: translateY(10px) scale(0.96); }
    to { opacity: 1; transform: translateY(0) scale(1); }
}
```

---

### Шаг 5.2. Обновление семантической разметки `wwwroot/index.html`

Открой `wwwroot/index.html` и полностью замени его содержимое. Разметка включает:
- подключение шрифтов **Plus Jakarta Sans** & **Inter** и иконок **Lucide Icons**;
- все 4 Bento-плитки (с демонстрационной превью-разметкой, чтобы ты сразу оценил дизайн, а также заготовленные контейнеры для Skeletons, Empty States и Error States, которые оживут в Фазе 6);
- 3 модальных окна (Профиль, Новая привычка, Веса рекомендаций) и контейнер уведомлений.

```html
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>AuraDash — Персональный Bento-дашборд</title>

    <!-- Google Fonts: Plus Jakarta Sans & Inter -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">

    <!-- Modular CSS Architecture -->
    <link rel="stylesheet" href="/css/theme.css">
    <link rel="stylesheet" href="/css/layout.css">
    <link rel="stylesheet" href="/css/components.css">

    <!-- Lucide Icons CDN -->
    <script src="https://unpkg.com/lucide@latest/dist/umd/lucide.min.js" defer></script>
</head>
<body>
    <div class="app-shell">
        <!-- ======================== TOPBAR ======================== -->
        <header class="topbar">
            <div class="topbar-brand">
                <div class="brand-mark" aria-hidden="true">
                    <i data-lucide="layout-grid" width="20" height="20"></i>
                </div>
                <div class="brand-title-wrap">
                    <h1 class="brand-title">AuraDash</h1>
                    <p class="brand-subtitle" id="header-date-subtitle">Персональный дашборд: календарь, привычки и умные новости</p>
                </div>
            </div>

            <div class="topbar-actions">
                <span class="pill pill--live" id="api-status-pill" aria-live="polite">
                    <span class="status-dot"></span>
                    <span class="btn-label-hide-xs">SQLite Sync</span>
                </span>

                <button type="button" class="btn btn-secondary btn-icon" id="btn-theme-toggle" aria-label="Переключить светлую и темную тему" title="Сменить тему">
                    <span class="icon-moon"><i data-lucide="moon" width="17" height="17"></i></span>
                    <span class="icon-sun"><i data-lucide="sun" width="17" height="17"></i></span>
                </button>

                <button type="button" class="btn btn-primary btn-sm" id="btn-header-profile">
                    <i data-lucide="sliders-horizontal" width="15" height="15"></i>
                    <span class="btn-label-hide-xs">Профиль</span>
                </button>
            </div>
        </header>

        <!-- ======================== BENTO GRID ======================== -->
        <main class="bento-grid">

            <!-- ========== ПЛИТКА 1: ПРОФИЛЬ И АСТРОЛОГИЯ ========== -->
            <section class="bento-card bento-tile--profile" aria-labelledby="tile-profile-title">
                <div class="card-header">
                    <div class="card-title-group">
                        <div class="card-icon-badge">
                            <i data-lucide="user-round" width="18" height="18"></i>
                        </div>
                        <div>
                            <h2 class="card-title" id="tile-profile-title">Профиль и астро-профиль</h2>
                            <p class="card-subtitle">Возраст, знак и ваши интересы</p>
                        </div>
                    </div>
                    <button type="button" class="btn btn-secondary btn-sm" id="btn-edit-profile">
                        <i data-lucide="pencil" width="14" height="14"></i>
                        <span>Настроить</span>
                    </button>
                </div>

                <div class="profile-hero">
                    <div class="profile-avatar" id="profile-avatar" aria-hidden="true">П</div>
                    <div class="profile-identity">
                        <div class="profile-name" id="profile-name">Пользователь</div>
                        <div class="profile-meta" id="profile-birthdate">Дата рождения не указана</div>
                    </div>
                </div>

                <div class="age-kpi-grid tabular-nums" aria-label="Точный возраст">
                    <div class="age-kpi-box">
                        <span class="age-kpi-value" id="age-years">—</span>
                        <span class="age-kpi-label">лет</span>
                    </div>
                    <div class="age-kpi-box">
                        <span class="age-kpi-value" id="age-months">—</span>
                        <span class="age-kpi-label">месяцев</span>
                    </div>
                    <div class="age-kpi-box">
                        <span class="age-kpi-value" id="age-days">—</span>
                        <span class="age-kpi-label">дней</span>
                    </div>
                </div>

                <div class="zodiac-banner" id="zodiac-banner">
                    <div class="zodiac-left">
                        <div class="zodiac-symbol" id="zodiac-symbol">✨</div>
                        <div>
                            <div class="zodiac-name" id="zodiac-name">Знак не определен</div>
                            <div class="zodiac-sub" id="zodiac-element">Укажите дату рождения</div>
                        </div>
                    </div>
                    <span class="pill pill--indigo">Астро</span>
                </div>

                <div>
                    <div class="interests-section-title">Выбранные интересы</div>
                    <div class="interest-tags" id="profile-interests">
                        <span class="interest-tag">💻 IT и разработка</span>
                        <span class="interest-tag">🔬 Наука и космос</span>
                    </div>
                </div>
            </section>

            <!-- ========== ПЛИТКА 2: КАЛЕНДАРЬ И ТРЕКЕР ПРИВЫЧЕК ========== -->
            <section class="bento-card bento-tile--habits" aria-labelledby="tile-habits-title">
                <div class="card-header">
                    <div class="card-title-group">
                        <div class="card-icon-badge card-icon-badge--emerald">
                            <i data-lucide="calendar-check-2" width="18" height="18"></i>
                        </div>
                        <div>
                            <h2 class="card-title" id="tile-habits-title">Календарь и трекер привычек</h2>
                            <p class="card-subtitle">Отметки привязаны к выбранной дате</p>
                        </div>
                    </div>
                    <div class="card-actions">
                        <button type="button" class="btn btn-primary btn-sm" id="btn-add-habit">
                            <i data-lucide="plus" width="15" height="15"></i>
                            <span>Новая привычка</span>
                        </button>
                    </div>
                </div>

                <div class="habits-workspace">
                    <!-- Интерактивный мини-календарь -->
                    <aside class="calendar-panel" aria-label="Интерактивный календарь">
                        <div class="calendar-header">
                            <span class="calendar-month-label" id="calendar-month-label">май 2025</span>
                            <div class="calendar-nav">
                                <button type="button" class="btn btn-ghost btn-icon" id="btn-cal-prev" aria-label="Предыдущий месяц">
                                    <i data-lucide="chevron-left" width="16" height="16"></i>
                                </button>
                                <button type="button" class="btn btn-secondary btn-sm" id="btn-cal-today">Сегодня</button>
                                <button type="button" class="btn btn-ghost btn-icon" id="btn-cal-next" aria-label="Следующий месяц">
                                    <i data-lucide="chevron-right" width="16" height="16"></i>
                                </button>
                            </div>
                        </div>

                        <div class="calendar-weekdays" aria-hidden="true">
                            <span>Пн</span><span>Вт</span><span>Ср</span><span>Чт</span><span>Пт</span><span>Сб</span><span>Вс</span>
                        </div>

                        <div class="calendar-grid tabular-nums" id="calendar-grid" role="grid">
                            <!-- Превью для Фазы 5 (будет динамически рендериться в Фазе 6) -->
                            <button type="button" class="cal-day cal-day--outside">28</button>
                            <button type="button" class="cal-day cal-day--outside">29</button>
                            <button type="button" class="cal-day cal-day--outside">30</button>
                            <button type="button" class="cal-day">1<span class="cal-day-dot"></span></button>
                            <button type="button" class="cal-day">2<span class="cal-day-dot"></span></button>
                            <button type="button" class="cal-day">3</button>
                            <button type="button" class="cal-day">4</button>
                            <button type="button" class="cal-day">5<span class="cal-day-dot"></span></button>
                            <button type="button" class="cal-day">6</button>
                            <button type="button" class="cal-day">7<span class="cal-day-dot"></span></button>
                            <button type="button" class="cal-day">8</button>
                            <button type="button" class="cal-day">9</button>
                            <button type="button" class="cal-day cal-day--today cal-day--selected">10<span class="cal-day-dot"></span></button>
                            <button type="button" class="cal-day">11</button>
                        </div>
                    </aside>

                    <!-- Список привычек на выбранный день -->
                    <div class="habits-panel">
                        <div class="habits-progress-wrap">
                            <div class="habits-progress-meta">
                                <span id="habits-selected-date-label">Сегодня, 10 мая</span>
                                <span class="tabular-nums" id="habits-progress-text">1 / 2 (50%)</span>
                            </div>
                            <div class="progress-track" role="progressbar" aria-valuemin="0" aria-valuemax="100" aria-valuenow="50" id="habits-progressbar">
                                <div class="progress-fill" id="habits-progress-fill" style="width: 50%;"></div>
                            </div>
                        </div>

                        <!-- Скелетон загрузки привычек -->
                        <div class="skeleton-stack" id="habits-skeleton" hidden>
                            <div class="skeleton-card">
                                <div class="skeleton-line skeleton-line--title"></div>
                                <div class="skeleton-line skeleton-line--short"></div>
                            </div>
                            <div class="skeleton-card">
                                <div class="skeleton-line skeleton-line--title"></div>
                                <div class="skeleton-line skeleton-line--short"></div>
                            </div>
                        </div>

                        <!-- Пустое состояние привычек -->
                        <div class="empty-state" id="habits-empty" hidden>
                            <div class="empty-state-icon">
                                <i data-lucide="sparkles" width="22" height="22"></i>
                            </div>
                            <div class="empty-state-title">Привычек пока нет</div>
                            <p class="empty-state-desc">Создайте первую полезную привычку и начните собирать ежедневные стрики.</p>
                            <button type="button" class="btn btn-primary btn-sm" id="btn-empty-add-habit">
                                <i data-lucide="plus" width="14" height="14"></i>
                                <span>Добавить привычку</span>
                            </button>
                        </div>

                        <!-- Список привычек (превью для Фазы 5) -->
                        <div class="habits-list" id="habits-list">
                            <article class="habit-item is-completed">
                                <div class="habit-main">
                                    <button type="button" class="habit-checkbox" aria-label="Отметить привычку">
                                        <i data-lucide="check" width="14" height="14"></i>
                                    </button>
                                    <div class="habit-icon-pill">💧</div>
                                    <div class="habit-text">
                                        <div class="habit-title">Стакан воды утром</div>
                                        <div class="habit-desc">Сразу после пробуждения</div>
                                    </div>
                                </div>
                                <div class="habit-meta-actions">
                                    <span class="streak-badge tabular-nums" title="Текущая серия дней">🔥 5 дн.</span>
                                    <button type="button" class="btn btn-danger-ghost" aria-label="Удалить привычку">
                                        <i data-lucide="trash-2" width="15" height="15"></i>
                                    </button>
                                </div>
                            </article>

                            <article class="habit-item">
                                <div class="habit-main">
                                    <button type="button" class="habit-checkbox" aria-label="Отметить привычку">
                                        <i data-lucide="check" width="14" height="14"></i>
                                    </button>
                                    <div class="habit-icon-pill">📚</div>
                                    <div class="habit-text">
                                        <div class="habit-title">Чтение технической литературы</div>
                                        <div class="habit-desc">Минимум 20 минут в тишине</div>
                                    </div>
                                </div>
                                <div class="habit-meta-actions">
                                    <span class="streak-badge tabular-nums" title="Текущая серия дней">🔥 2 дн.</span>
                                    <button type="button" class="btn btn-danger-ghost" aria-label="Удалить привычку">
                                        <i data-lucide="trash-2" width="15" height="15"></i>
                                    </button>
                                </div>
                            </article>
                        </div>
                    </div>
                </div>
            </section>

            <!-- ========== ПЛИТКА 3: МИСТИЧЕСКИЙ И РАЗВЛЕКАТЕЛЬНЫЙ БЛОК ========== -->
            <section class="bento-card bento-tile--mystic" aria-labelledby="tile-mystic-title">
                <div class="card-header">
                    <div class="card-title-group">
                        <div class="card-icon-badge card-icon-badge--amber">
                            <i data-lucide="sparkles" width="18" height="18"></i>
                        </div>
                        <div>
                            <h2 class="card-title" id="tile-mystic-title">Мистический уголок</h2>
                            <p class="card-subtitle">Настрой дня, гороскоп, Таро и кубик</p>
                        </div>
                    </div>
                    <span class="pill pill--warn" title="Развлекательный функционал не является руководством к действию">
                        <i data-lucide="info" width="12" height="12"></i>
                        <span>Только для развлечения</span>
                    </span>
                </div>

                <div class="mystic-stack">
                    <!-- Аффирмация -->
                    <div class="affirmation-box">
                        <div class="mystic-box-label">
                            <span>Психологическая установка дня</span>
                            <span class="pill pill--indigo" id="affirmation-focus">Фокус</span>
                        </div>
                        <p class="affirmation-quote" id="affirmation-text">«Маленькие ежедневные шаги неизбежно приводят меня к большим результатам.»</p>
                    </div>

                    <!-- Персональный гороскоп -->
                    <div class="horoscope-box">
                        <div class="mystic-box-label">
                            <span>Гороскоп на выбранный день</span>
                            <span id="horoscope-zodiac-tag">Entertainment Only</span>
                        </div>
                        <p class="horoscope-text" id="horoscope-text">Укажите дату рождения в профиле, чтобы получать персональный гороскоп на каждый день (только для развлечения).</p>
                    </div>
                </div>

                <!-- Таро (3D Flip) + Кубик D6 (3D Cube) -->
                <div class="mystic-interactive-grid">
                    <!-- 3D Таро -->
                    <div class="tarot-scene">
                        <div class="tarot-card" id="tarot-card">
                            <!-- Рубашка карты (начальное состояние) -->
                            <div class="tarot-face tarot-face--back">
                                <div class="tarot-arcana-num">Карта дня • 1 в день</div>
                                <div class="tarot-ornament" aria-hidden="true">🌙</div>
                                <div>
                                    <div class="tarot-card-name">Старший Аркан Таро</div>
                                    <p class="card-subtitle" style="color: #fde68a; margin-top: 4px;">Сфокусируйтесь на вопросе дня и откройте карту</p>
                                </div>
                                <button type="button" class="btn btn-primary btn-sm" id="btn-draw-tarot">
                                    <i data-lucide="wand-sparkles" width="15" height="15"></i>
                                    <span>Вытянуть карту</span>
                                </button>
                            </div>

                            <!-- Лицевая сторона карты (после переворота на 180°) -->
                            <div class="tarot-face tarot-face--front">
                                <div class="tarot-front-top">
                                    <span class="tarot-arcana-num" id="tarot-arcana">Аркан XVII</span>
                                    <span class="pill pill--warn" id="tarot-lock-badge">Открыта сегодня</span>
                                </div>
                                <div class="tarot-card-head">
                                    <span class="tarot-card-symbol" id="tarot-symbol">⭐</span>
                                    <div>
                                        <div class="tarot-card-name" id="tarot-name">Звезда</div>
                                        <div class="tarot-card-keywords" id="tarot-keywords">Вдохновение, надежда, ориентир</div>
                                    </div>
                                </div>
                                <p class="tarot-card-meaning" id="tarot-meaning">Светлый период ясности и веры в выбранное направление.</p>
                                <div class="tarot-card-advice" id="tarot-advice">Совет: держите перед глазами долгосрочную цель.</div>
                                <button type="button" class="btn btn-secondary btn-sm" id="btn-reset-tarot">
                                    <i data-lucide="rotate-ccw" width="14" height="14"></i>
                                    <span>Сбросить карту</span>
                                </button>
                            </div>
                        </div>
                    </div>

                    <!-- 3D Кубик D6 -->
                    <div class="dice-panel">
                        <div class="mystic-box-label" style="margin: 0; width: 100%;">
                            <span>Кубик D6</span>
                            <span class="tabular-nums" id="dice-result-value">Грань: —</span>
                        </div>

                        <div class="dice-stage" aria-live="polite">
                            <div class="dice-tilt">
                                <div class="dice-cube" id="dice-cube" data-value="5">
                                    <!-- Face 1 -->
                                    <div class="dice-face dice-face--1">
                                        <span class="pip pip--c"></span>
                                    </div>
                                    <!-- Face 2 -->
                                    <div class="dice-face dice-face--2">
                                        <span class="pip pip--tl"></span><span class="pip pip--br"></span>
                                    </div>
                                    <!-- Face 3 -->
                                    <div class="dice-face dice-face--3">
                                        <span class="pip pip--tl"></span><span class="pip pip--c"></span><span class="pip pip--br"></span>
                                    </div>
                                    <!-- Face 4 -->
                                    <div class="dice-face dice-face--4">
                                        <span class="pip pip--tl"></span><span class="pip pip--tr"></span>
                                        <span class="pip pip--bl"></span><span class="pip pip--br"></span>
                                    </div>
                                    <!-- Face 5 -->
                                    <div class="dice-face dice-face--5">
                                        <span class="pip pip--tl"></span><span class="pip pip--tr"></span>
                                        <span class="pip pip--c"></span>
                                        <span class="pip pip--bl"></span><span class="pip pip--br"></span>
                                    </div>
                                    <!-- Face 6 -->
                                    <div class="dice-face dice-face--6">
                                        <span class="pip pip--tl"></span><span class="pip pip--tr"></span>
                                        <span class="pip pip--ml"></span><span class="pip pip--mr"></span>
                                        <span class="pip pip--bl"></span><span class="pip pip--br"></span>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <p class="dice-interpretation" id="dice-interpretation">Бросьте кубик для случайного решения дня.</p>

                        <button type="button" class="btn btn-secondary btn-sm" id="btn-roll-dice" style="width: 100%;">
                            <i data-lucide="dices" width="15" height="15"></i>
                            <span>Бросить кубик</span>
                        </button>
                    </div>
                </div>
            </section>

            <!-- ========== ПЛИТКА 4: УМНАЯ ЛЕНТА НОВОСТЕЙ & EXPLAINABLE AI ========== -->
            <section class="bento-card bento-tile--news" aria-labelledby="tile-news-title">
                <div class="card-header">
                    <div class="card-title-group">
                        <div class="card-icon-badge card-icon-badge--violet">
                            <i data-lucide="newspaper" width="18" height="18"></i>
                        </div>
                        <div>
                            <h2 class="card-title" id="tile-news-title">Интеллектуальная лента новостей</h2>
                            <p class="card-subtitle">Персонализация по интересам и весам реакций</p>
                        </div>
                    </div>

                    <div class="card-actions">
                        <span class="pill pill--live" id="news-source-badge">
                            <span class="status-dot"></span>
                            <span>RSS Live</span>
                        </span>
                        <button type="button" class="btn btn-secondary btn-sm" id="btn-view-weights" title="Посмотреть текущие веса интересов">
                            <i data-lucide="bar-chart-3" width="14" height="14"></i>
                            <span>Веса</span>
                        </button>
                        <button type="button" class="btn btn-ghost btn-sm" id="btn-refresh-news" title="Обновить ленту новостей">
                            <i data-lucide="refresh-cw" width="14" height="14"></i>
                            <span>Обновить</span>
                        </button>
                    </div>
                </div>

                <!-- Graceful Degradation / Error State Banner -->
                <div class="news-alert-banner" id="news-alert-banner" role="alert" hidden>
                    <div class="news-alert-info">
                        <i data-lucide="alert-triangle" width="16" height="16"></i>
                        <span id="news-alert-text">Часть источников временно недоступна.</span>
                    </div>
                    <button type="button" class="btn btn-secondary btn-sm" id="btn-news-retry">Повторить</button>
                </div>

                <!-- Скелетоны новостей (Shimmer) -->
                <div class="skeleton-stack" id="news-skeleton" hidden>
                    <div class="skeleton-card">
                        <div class="skeleton-line skeleton-line--short"></div>
                        <div class="skeleton-line skeleton-line--title"></div>
                        <div class="skeleton-line skeleton-line--full"></div>
                    </div>
                    <div class="skeleton-card">
                        <div class="skeleton-line skeleton-line--short"></div>
                        <div class="skeleton-line skeleton-line--title"></div>
                        <div class="skeleton-line skeleton-line--full"></div>
                    </div>
                    <div class="skeleton-card">
                        <div class="skeleton-line skeleton-line--short"></div>
                        <div class="skeleton-line skeleton-line--title"></div>
                        <div class="skeleton-line skeleton-line--full"></div>
                    </div>
                </div>

                <!-- Пустое / Офлайн состояние новостей -->
                <div class="empty-state" id="news-empty" hidden>
                    <div class="empty-state-icon">
                        <i data-lucide="wifi-off" width="22" height="22"></i>
                    </div>
                    <div class="empty-state-title">Новости временно недоступны</div>
                    <p class="empty-state-desc">Не удалось получить данные от RSS-источников. Проверьте подключение и повторите запрос.</p>
                    <button type="button" class="btn btn-primary btn-sm" id="btn-news-empty-retry">
                        <i data-lucide="refresh-cw" width="14" height="14"></i>
                        <span>Повторить загрузку</span>
                    </button>
                </div>

                <!-- Лента новостей (превью для Фазы 5) -->
                <div class="news-list" id="news-list">
                    <article class="news-card">
                        <div class="news-card-top">
                            <div class="news-meta-left">
                                <span class="pill pill--indigo">💻 IT и разработка</span>
                                <span class="news-source">Хабр</span>
                                <span>• 25 мин назад</span>
                            </div>
                            <span class="news-score-pill tabular-nums" title="Итоговый скор релевантности">⚡ 1.72</span>
                        </div>

                        <a href="#news-preview" class="news-title-link">
                            Архитектура высоконагруженных систем на .NET 8: бенчмарки и оптимизация памяти
                        </a>
                        <p class="news-summary">
                            Практический разбор Span&lt;T&gt;, пулинга объектов и настройки EF Core для снижения аллокаций в production-сервисах.
                        </p>

                        <div class="news-card-footer">
                            <button type="button" class="explain-toggle-btn" aria-expanded="false">
                                <i data-lucide="brain-circuit" width="14" height="14"></i>
                                <span>Почему это показано мне?</span>
                            </button>

                            <div class="feedback-group">
                                <button type="button" class="feedback-btn feedback-btn--like" aria-pressed="false">
                                    <i data-lucide="thumbs-up" width="13" height="13"></i>
                                    <span>Интересно</span>
                                </button>
                                <button type="button" class="feedback-btn feedback-btn--dislike" aria-pressed="false">
                                    <i data-lucide="thumbs-down" width="13" height="13"></i>
                                    <span>Не интересно</span>
                                </button>
                            </div>
                        </div>

                        <div class="explain-drawer">
                            <div>Высокий вес интереса «IT и разработка» (+40%), отмечено похожих: 3</div>
                            <div class="explain-metrics tabular-nums">
                                <span>Вес категории: 1.40</span>
                                <span>• Свежесть: +0.32</span>
                                <span>• Лайков в теме: 3</span>
                            </div>
                        </div>
                    </article>

                    <article class="news-card">
                        <div class="news-card-top">
                            <div class="news-meta-left">
                                <span class="pill">🔬 Наука и космос</span>
                                <span class="news-source">N+1</span>
                                <span>• 1 ч назад</span>
                            </div>
                            <span class="news-score-pill tabular-nums">⚡ 1.54</span>
                        </div>

                        <a href="#news-preview" class="news-title-link">
                            Новые данные телескопа «Джеймс Уэбб» уточнили состав атмосферы экзопланеты
                        </a>
                        <p class="news-summary">
                            Спектроскопический анализ выявил следы водяного пара и метана на расстоянии 120 световых лет.
                        </p>

                        <div class="news-card-footer">
                            <button type="button" class="explain-toggle-btn" aria-expanded="false">
                                <i data-lucide="brain-circuit" width="14" height="14"></i>
                                <span>Почему это показано мне?</span>
                            </button>

                            <div class="feedback-group">
                                <button type="button" class="feedback-btn feedback-btn--like" aria-pressed="false">
                                    <i data-lucide="thumbs-up" width="13" height="13"></i>
                                    <span>Интересно</span>
                                </button>
                                <button type="button" class="feedback-btn feedback-btn--dislike" aria-pressed="false">
                                    <i data-lucide="thumbs-down" width="13" height="13"></i>
                                    <span>Не интересно</span>
                                </button>
                            </div>
                        </div>
                    </article>
                </div>
            </section>
        </main>

        <!-- ======================== FOOTER ======================== -->
        <footer class="app-footer">
            <span>AuraDash • ASP.NET Core Web API + SQLite + Native Bento UI</span>
            <div class="footer-links">
                <a href="/swagger" target="_blank" rel="noopener noreferrer" class="footer-link">
                    <i data-lucide="braces" width="14" height="14"></i>
                    <span>Swagger API Docs</span>
                </a>
            </div>
        </footer>
    </div>

    <!-- ======================== MODAL 1: ПРОФИЛЬ И ИНТЕРЕСЫ ======================== -->
    <div class="modal-overlay" id="modal-profile" role="dialog" aria-modal="true" aria-labelledby="modal-profile-title">
        <div class="modal-panel">
            <div class="modal-header">
                <h3 class="modal-title" id="modal-profile-title">Настройка профиля и интересов</h3>
                <button type="button" class="btn btn-ghost btn-icon" data-close-modal="modal-profile" aria-label="Закрыть окно">
                    <i data-lucide="x" width="18" height="18"></i>
                </button>
            </div>

            <form id="form-profile" novalidate>
                <div style="display: flex; flex-direction: column; gap: 16px;">
                    <div class="form-group">
                        <label class="form-label" for="input-display-name">Ваше имя</label>
                        <input type="text" class="form-control" id="input-display-name" maxlength="100" required placeholder="Например, Алексей">
                    </div>

                    <div class="form-group">
                        <label class="form-label" for="input-birth-date">Дата рождения</label>
                        <input type="date" class="form-control" id="input-birth-date" min="1900-01-01">
                    </div>

                    <div class="form-group">
                        <span class="form-label">Сферы интересов (влияют на стартовые веса новостей)</span>
                        <div class="chip-picker" id="modal-interests-grid">
                            <button type="button" class="chip-option is-selected">💻 IT и разработка</button>
                            <button type="button" class="chip-option">🚀 Технологии и гаджеты</button>
                            <button type="button" class="chip-option is-selected">🔬 Наука и космос</button>
                            <button type="button" class="chip-option">🌍 Мир и события</button>
                            <button type="button" class="chip-option">📈 Бизнес и финансы</button>
                            <button type="button" class="chip-option">🎨 Дизайн и UX</button>
                        </div>
                    </div>

                    <div class="form-error" id="profile-form-error" hidden></div>

                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-close-modal="modal-profile">Отмена</button>
                        <button type="submit" class="btn btn-primary" id="btn-save-profile">Сохранить профиль</button>
                    </div>
                </div>
            </form>
        </div>
    </div>

    <!-- ======================== MODAL 2: НОВАЯ ПРИВЫЧКА ======================== -->
    <div class="modal-overlay" id="modal-habit" role="dialog" aria-modal="true" aria-labelledby="modal-habit-title">
        <div class="modal-panel">
            <div class="modal-header">
                <h3 class="modal-title" id="modal-habit-title">Создать привычку</h3>
                <button type="button" class="btn btn-ghost btn-icon" data-close-modal="modal-habit" aria-label="Закрыть окно">
                    <i data-lucide="x" width="18" height="18"></i>
                </button>
            </div>

            <form id="form-habit" novalidate>
                <div style="display: flex; flex-direction: column; gap: 16px;">
                    <div class="form-group">
                        <label class="form-label" for="input-habit-title">Название привычки</label>
                        <input type="text" class="form-control" id="input-habit-title" maxlength="120" required placeholder="Например, Утренняя зарядка 15 мин">
                    </div>

                    <div class="form-group">
                        <label class="form-label" for="input-habit-desc">Краткое описание (необязательно)</label>
                        <input type="text" class="form-control" id="input-habit-desc" maxlength="400" placeholder="Растяжка и разминка перед работой">
                    </div>

                    <div class="form-group">
                        <span class="form-label">Иконка</span>
                        <div class="chip-picker" id="habit-icon-picker">
                            <button type="button" class="chip-option is-selected" data-icon="✨">✨</button>
                            <button type="button" class="chip-option" data-icon="💧">💧</button>
                            <button type="button" class="chip-option" data-icon="🏃">🏃</button>
                            <button type="button" class="chip-option" data-icon="📚">📚</button>
                            <button type="button" class="chip-option" data-icon="🧘">🧘</button>
                            <button type="button" class="chip-option" data-icon="💻">💻</button>
                            <button type="button" class="chip-option" data-icon="🥗">🥗</button>
                            <button type="button" class="chip-option" data-icon="🌙">🌙</button>
                        </div>
                    </div>

                    <div class="form-group">
                        <span class="form-label">Цветовой акцент</span>
                        <div class="color-swatches" id="habit-color-picker">
                            <button type="button" class="color-swatch is-selected" data-color="#6366F1" style="background: #6366F1;" aria-label="Индиго"></button>
                            <button type="button" class="color-swatch" data-color="#8B5CF6" style="background: #8B5CF6;" aria-label="Фиолетовый"></button>
                            <button type="button" class="color-swatch" data-color="#10B981" style="background: #10B981;" aria-label="Изумрудный"></button>
                            <button type="button" class="color-swatch" data-color="#F59E0B" style="background: #F59E0B;" aria-label="Янтарный"></button>
                            <button type="button" class="color-swatch" data-color="#EC4899" style="background: #EC4899;" aria-label="Розовый"></button>
                            <button type="button" class="color-swatch" data-color="#06B6D4" style="background: #06B6D4;" aria-label="Бирюзовый"></button>
                        </div>
                    </div>

                    <div class="form-error" id="habit-form-error" hidden></div>

                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-close-modal="modal-habit">Отмена</button>
                        <button type="submit" class="btn btn-primary" id="btn-save-habit">Создать привычку</button>
                    </div>
                </div>
            </form>
        </div>
    </div>

    <!-- ======================== MODAL 3: ПРОФИЛЬ ВЕСОВ РЕКОМЕНДАЦИЙ ======================== -->
    <div class="modal-overlay" id="modal-weights" role="dialog" aria-modal="true" aria-labelledby="modal-weights-title">
        <div class="modal-panel">
            <div class="modal-header">
                <h3 class="modal-title" id="modal-weights-title">Веса рекомендательной системы</h3>
                <button type="button" class="btn btn-ghost btn-icon" data-close-modal="modal-weights" aria-label="Закрыть окно">
                    <i data-lucide="x" width="18" height="18"></i>
                </button>
            </div>

            <p class="card-subtitle">
                Текущие веса категорий рассчитываются из выбранных вами интересов и ваших отметок «Интересно» (+0.3) / «Не интересно» (-0.4).
            </p>

            <div class="weights-list" id="weights-list">
                <div class="weight-row">
                    <div class="weight-row-top">
                        <span>💻 IT и разработка</span>
                        <span class="tabular-nums">1.40 (+40%)</span>
                    </div>
                    <div class="weight-bar-track">
                        <div class="weight-bar-fill" style="width: 35%;"></div>
                    </div>
                </div>
            </div>

            <div class="modal-footer" style="justify-content: space-between;">
                <button type="button" class="btn btn-secondary" id="btn-modal-reset-weights">
                    <i data-lucide="rotate-ccw" width="14" height="14"></i>
                    <span>Сбросить к дефолтным</span>
                </button>
                <button type="button" class="btn btn-primary" data-close-modal="modal-weights">Готово</button>
            </div>
        </div>
    </div>

    <!-- ======================== TOAST NOTIFICATIONS ======================== -->
    <div class="toast-container" id="toast-container" aria-live="polite" aria-atomic="true"></div>

    <!-- Инициализация иконок Lucide для визуальной проверки Фазы 5 (ES6 модули подключим на Фазе 6) -->
    <script>
        window.addEventListener('DOMContentLoaded', () => {
            if (window.lucide) {
                window.lucide.createIcons();
            }
        });
    </script>
</body>
</html>
```

---

### Шаг 5.3. Как проверить верстку и дизайн перед написанием JS (Фаза 6)

1. Нажми **Ctrl + S** для сохранения всех измененных файлов и запусти проект (**F5**).
2. Открой **Chrome / Edge DevTools (F12)** и протестируй все ключевые состояния интерфейса прямо через консоль браузера (**Console**):
   - **Проверка Светлой темы (Light Theme):**
     ```js
     document.documentElement.setAttribute('data-theme', 'light')
     ```
     *(Обратно на темную: `document.documentElement.removeAttribute('data-theme')`)*
   - **Проверка 3D-переворота карты Таро:**
     ```js
     document.getElementById('tarot-card').classList.toggle('is-flipped')
     ```
   - **Проверка всех граней 3D-кубика D6 (`1..6`):**
     ```js
     document.getElementById('dice-cube').dataset.value = '6'
     ```
   - **Проверка анимации скелетона новостей (Shimmer):**
     ```js
     document.getElementById('news-list').hidden = true;
     document.getElementById('news-skeleton').hidden = false;
     ```
   - **Проверка модального окна и backdrop-blur:**
     ```js
     document.getElementById('modal-profile').classList.toggle('is-open')
     ```
   - **Проверка адаптивности:** включи режим **Toggle Device Toolbar (Ctrl + Shift + M)** и проверь ширины `360px` (смартфон), `768px` (планшет) и `1440px+` (десктоп), убедившись, что нет горизонтального скролла.

---

### Чеклист выполненного на ФАЗЕ 5:
- [x] Подключены современные шрифты (**Plus Jakarta Sans**, **Inter**) и векторные иконки **Lucide Icons**.
- [x] Реализована модульная система CSS (`theme.css`, `layout.css`, `components.css`) с поддержкой темной (Glassmorphism) и светлой (минимализм) тем через CSS-переменные.
- [x] Собрана адаптивная 12-колоночная сетка **Bento Grid** с поддержкой экранов от `360px` до `4K`.
- [x] Сверстаны 3D-анимация переворота карты Таро (`perspective` + CSS Grid overlap), 6-гранный 3D-кубик D6, пружинные чекбоксы, скелетоны (`shimmer`), пустые/ошибочные состояния и 3 модальных окна.

Как выглядит интерфейс в браузере? Если готов прислать скриншоты на дизайн-ревью — присылай, разберем каждый пиксель! Или, если всё нравится и визуально проверено, подтверди: переходим к **ФАЗЕ 6** (написание модульного Vanilla ES6+ JavaScript и оживление всего дашборда)?

---

## You

Дизайн и верстка выглядят потрясающе! Все компоненты, 3D-трансформации, переключение тем и адаптивная Bento-сетка работают идеально.

Переходим к **ФАЗЕ 6: Разработка клиентской архитектуры на нативном Vanilla JavaScript (ES6+ модули) и полное оживление дашборда**.

Сейчас выступай в роли **Lead Frontend Architect**. Нам нужно превратить статичный макет в динамическое, реактивное Single-Page приложение без использования сторонних фреймворков (без React/Vue), опираясь исключительно на стандарты современного веба (ES6 Modules, Fetch API, Custom Events / Store pattern, CSS Variables).

---

### АРХИТЕКТУРНЫЕ ТРЕБОВАНИЯ К JS:

1. **Модульность (ES6 Modules):**
   Никакого спагетти-кода в одном файле. Код должен быть разбит по папкам, созданным на Фазе 1:
   - `wwwroot/js/api/client.js` — типизированный HTTP-клиент (Fetch-обертка с обработкой сетевых сбоев, ProblemDetails, CancellationToken и тостами ошибок).
   - `wwwroot/js/state/store.js` — централизованное хранилище состояния (выбранная дата `selectedDate`, профиль, привычки, развлечения, новостные веса) с подпиской на изменения (Observer pattern или EventTarget).
   - `wwwroot/js/components/toasts.js` — модуль всплывающих уведомлений (Success, Error, Info).
   - `wwwroot/js/components/theme.js` — управление темой (Dark/Light) с сохранением в `localStorage` и реакцией на системные настройки `prefers-color-scheme`.
   - `wwwroot/js/components/profile.js` — модалка профиля, валидация даты рождения (запрет будущих дат), интерактивный выбор интересов, рендеринг KPI возраста и знака зодиака.
   - `wwwroot/js/components/calendar.js` — интерактивный календарь: генерация сетки месяца, навигация (вперед/назад/сегодня), переключение активной даты, запрос сводки месяца (`/api/habits/calendar-summary`) и отображение зеленых точек-индикаторов выполненных привычек.
   - `wwwroot/js/components/habits.js` — трекер привычек: отображение списка на выбранный день, переключение выполнения (Toggle) с пружинной анимацией чекбокса, пересчет общего прогресс-бара дня, подсчет стриков (🔥), удаление привычки, создание новой через модалку с выбором иконки и цвета.
   - `wwwroot/js/components/entertainment.js` — мистический блок: вывод аффирмации и персонального гороскопа под выбранную дату, 3D-переворот карты Таро (`is-flipped`) с анимацией, проверка блокировки («1 карта в день»), ручной сброс карты, физический бросок 3D-кубика D6 с анимацией вращения и выводом выпавшего числа (1–6).
   - `wwwroot/js/components/news.js` — умная лента: скелетоны загрузки, рендеринг новостей со скором релевантности, раскрытие блока "Explainable AI" («Почему это показано мне?»), кнопки «Интересно» / «Не интересно» с немедленным локальным обновлением и отправкой на бэкенд, модалка просмотра текущих весов с прогресс-барами, кнопка сброса адаптации и баннер сетевых ошибок с кнопкой «Повторить».
   - `wwwroot/js/app.js` — корневой файл инициализации: импорт всех модулей, начальная синхронизация с бэкендом, глобальное обновление иконок `lucide.createIcons()` после каждого рендера.

2. **Интерактивные правила из ТЗ (критично!):**
   - **Смена дня в календаре:** при клике на любой день календарь меняет `selectedDate`, и мгновенно перезапрашиваются данные привычек и развлекательного блока именно для этого дня.
   - **Принцип Explainable AI:** в карточке новости должна отображаться понятная причина выбора статьи бэкендом на основе весов интересов и прошлых реакций.
   - **Обработка Graceful Degradation:** если бэкенд возвращает флаг `isDegraded = true` для новостей, показывать информативный баннер без падения страницы.

3. **Связка с HTML:**
   - Показать, как подключить `<script type="module" src="/js/app.js"></script>` в `wwwroot/index.html`.

---

### ФОРМАТ ВЫДАЧИ:
- Выдай полный код каждого JavaScript-файла без пропусков и без заглушек (`// TODO: напиши сам`).
- Укажи точные пути для сохранения файлов в структуре проекта.
- В конце дай **сценарий комплексного тестирования готового приложения в браузере**, чтобы проверить сохранение в SQLite после перезагрузки страницы (F5).

Жду код фронтенд-логики!

---

## AI Studio

Отлично! Переходим к **ФАЗЕ 6** — построению реактивного клиентского ядра на чистом **ES6+ Vanilla JavaScript** без сторонних фреймворков.

Как Lead Frontend Architect, я выстраиваю строгую **ациклическую архитектуру зависимостей (DAG)**, чтобы исключить циклические импорты и гонки запросов:
1. **Слой 0 (База):** `toasts.js` (уведомления и DOM/XSS-утилиты), `theme.js` (Dark/Light + `localStorage` + `prefers-color-scheme`), `store.js` (реактивное состояние на нативном `EventTarget` + безопасные локальные утилиты для `DateOnly` без сдвига часовых поясов).
2. **Слой 1 (Сеть):** `api/client.js` (единая обертка над `fetch`, поддержка `AbortController` для отмены устаревших запросов при быстрых кликах по календарю, парсинг `ProblemDetails` и `ValidationProblemDetails`).
3. **Слой 2 (Виджеты):** `profile.js`, `calendar.js`, `habits.js`, `entertainment.js`, `news.js`.
4. **Слой 3 (Оркестратор):** `app.js` — связывает подписки между виджетами (смена дня в календаре → синхронное обновление привычек и мистики; изменение интересов/дат рождения → мгновенное обновление гороскопа и пересчет ленты новостей).

---

### Шаг 6.1. Инфраструктура: Уведомления, Тема, Хранилище и API-клиент

Создай или заполни в **Solution Explorer** следующие файлы (ПКМ по нужной папке → **Add** → **New Item...** → **JavaScript File**):

#### 1. `wwwroot/js/components/toasts.js`
```javascript
const toastContainer = document.getElementById('toast-container');

const TOAST_ICONS = {
    success: 'check-circle-2',
    error: 'alert-circle',
    info: 'info'
};

export function showToast(message, type = 'info', durationMs = 3800) {
    if (!toastContainer || !message) return;

    const toast = document.createElement('div');
    toast.className = `toast toast--${type}`;
    toast.setAttribute('role', 'status');

    const iconEl = document.createElement('i');
    iconEl.setAttribute('data-lucide', TOAST_ICONS[type] || 'info');
    iconEl.setAttribute('width', '18');
    iconEl.setAttribute('height', '18');

    const textEl = document.createElement('span');
    textEl.textContent = message;

    toast.append(iconEl, textEl);
    toastContainer.appendChild(toast);
    refreshIcons();

    window.setTimeout(() => {
        toast.style.opacity = '0';
        toast.style.transform = 'translateY(8px) scale(0.96)';
        toast.style.transition = 'opacity 0.2s ease, transform 0.2s ease';
        window.setTimeout(() => toast.remove(), 220);
    }, durationMs);
}

export function escapeHtml(value) {
    if (value === null || value === undefined) return '';
    return String(value)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;');
}

export function sanitizeHttpUrl(url) {
    try {
        const parsed = new URL(url);
        if (parsed.protocol === 'http:' || parsed.protocol === 'https:') {
            return parsed.href;
        }
    } catch {
        // Игнорируем невалидный URL
    }
    return '#';
}

export function sanitizeHexColor(color, fallback = '#6366F1') {
    return /^#[0-9a-fA-F]{6}$/.test(color || '') ? color : fallback;
}

export function refreshIcons() {
    if (window.lucide && typeof window.lucide.createIcons === 'function') {
        window.lucide.createIcons();
    }
}

export function openModal(modalId) {
    const overlay = document.getElementById(modalId);
    if (!overlay) return;
    overlay.classList.add('is-open');
    const firstInput = overlay.querySelector('input, button:not([data-close-modal])');
    if (firstInput) {
        window.setTimeout(() => firstInput.focus(), 60);
    }
}

export function closeModal(modalId) {
    const overlay = document.getElementById(modalId);
    if (!overlay) return;
    overlay.classList.remove('is-open');
}

export function initModalCloseDelegation() {
    document.addEventListener('click', (event) => {
        const closeBtn = event.target.closest('[data-close-modal]');
        if (closeBtn) {
            closeModal(closeBtn.getAttribute('data-close-modal'));
            return;
        }

        if (event.target.classList.contains('modal-overlay') && event.target.id) {
            closeModal(event.target.id);
        }
    });

    document.addEventListener('keydown', (event) => {
        if (event.key !== 'Escape') return;
        document.querySelectorAll('.modal-overlay.is-open').forEach((modal) => {
            modal.classList.remove('is-open');
        });
    });
}
```

#### 2. `wwwroot/js/components/theme.js`
```javascript
const STORAGE_KEY = 'auradash_theme';

export function initTheme() {
    const toggleBtn = document.getElementById('btn-theme-toggle');
    const saved = localStorage.getItem(STORAGE_KEY);
    const systemPrefersLight = window.matchMedia('(prefers-color-scheme: light)');

    const initialTheme = saved || (systemPrefersLight.matches ? 'light' : 'dark');
    applyTheme(initialTheme, toggleBtn);

    if (toggleBtn) {
        toggleBtn.addEventListener('click', () => {
            const current = document.documentElement.getAttribute('data-theme') === 'light' ? 'light' : 'dark';
            const next = current === 'light' ? 'dark' : 'light';
            localStorage.setItem(STORAGE_KEY, next);
            applyTheme(next, toggleBtn);
        });
    }

    systemPrefersLight.addEventListener('change', (e) => {
        if (!localStorage.getItem(STORAGE_KEY)) {
            applyTheme(e.matches ? 'light' : 'dark', toggleBtn);
        }
    });
}

function applyTheme(theme, toggleBtn) {
    if (theme === 'light') {
        document.documentElement.setAttribute('data-theme', 'light');
    } else {
        document.documentElement.removeAttribute('data-theme');
    }

    if (toggleBtn) {
        toggleBtn.setAttribute('aria-pressed', theme === 'light' ? 'true' : 'false');
    }
}
```

#### 3. `wwwroot/js/state/store.js`
```javascript
export function formatIsoDate(date) {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
}

export function parseIsoDate(isoString) {
    const [year, month, day] = isoString.split('-').map(Number);
    return new Date(year, month - 1, day);
}

export function getLocalTodayIso() {
    return formatIsoDate(new Date());
}

export function formatDisplayDate(isoString) {
    const todayIso = getLocalTodayIso();
    const yesterdayDate = new Date();
    yesterdayDate.setDate(yesterdayDate.getDate() - 1);
    const yesterdayIso = formatIsoDate(yesterdayDate);

    const parsed = parseIsoDate(isoString);
    const formatted = parsed.toLocaleDateString('ru-RU', {
        day: 'numeric',
        month: 'long'
    });

    if (isoString === todayIso) return `Сегодня, ${formatted}`;
    if (isoString === yesterdayIso) return `Вчера, ${formatted}`;

    return parsed.toLocaleDateString('ru-RU', {
        day: 'numeric',
        month: 'long',
        year: 'numeric'
    });
}

export function formatRelativeTime(utcIsoString) {
    if (!utcIsoString) return '';
    const date = new Date(utcIsoString);
    if (Number.isNaN(date.getTime())) return '';

    const diffMs = Date.now() - date.getTime();
    const diffMin = Math.floor(diffMs / 60000);

    if (diffMin < 1) return 'только что';
    if (diffMin < 60) return `${diffMin} мин назад`;

    const diffHours = Math.floor(diffMin / 60);
    if (diffHours < 24) return `${diffHours} ч назад`;

    const diffDays = Math.floor(diffHours / 24);
    if (diffDays === 1) return 'вчера';
    if (diffDays < 7) return `${diffDays} дн. назад`;

    return date.toLocaleDateString('ru-RU');
}

class DashboardStore extends EventTarget {
    constructor() {
        super();
        const now = new Date();
        this._state = {
            selectedDate: formatIsoDate(now),
            calendarYear: now.getFullYear(),
            calendarMonth: now.getMonth() + 1,
            profile: null,
            habitsBoard: null,
            monthSummary: null,
            entertainment: null,
            newsFeed: null
        };
    }

    getState() {
        return this._state;
    }

    set(key, value) {
        this._state = { ...this._state, [key]: value };
        this.dispatchEvent(new CustomEvent(`change:${key}`, { detail: value }));
        this.dispatchEvent(new CustomEvent('change', { detail: { key, value } }));
    }

    subscribe(key, handler) {
        const listener = (event) => handler(event.detail, this._state);
        this.addEventListener(`change:${key}`, listener);
        return () => this.removeEventListener(`change:${key}`, listener);
    }

    setSelectedDate(isoDate) {
        if (!isoDate || this._state.selectedDate === isoDate) return;
        const parsed = parseIsoDate(isoDate);
        const year = parsed.getFullYear();
        const month = parsed.getMonth() + 1;

        const monthChanged = year !== this._state.calendarYear || month !== this._state.calendarMonth;

        this._state = {
            ...this._state,
            selectedDate: isoDate,
            calendarYear: year,
            calendarMonth: month
        };

        this.dispatchEvent(new CustomEvent('change:selectedDate', { detail: isoDate }));
        if (monthChanged) {
            this.dispatchEvent(new CustomEvent('change:calendarMonth', { detail: { year, month } }));
        }
    }

    setCalendarMonth(year, month) {
        if (year === this._state.calendarYear && month === this._state.calendarMonth) return;
        this._state = {
            ...this._state,
            calendarYear: year,
            calendarMonth: month
        };
        this.dispatchEvent(new CustomEvent('change:calendarMonth', { detail: { year, month } }));
    }
}

export const store = new DashboardStore();
```

#### 4. `wwwroot/js/api/client.js`
```javascript
import { showToast } from '../components/toasts.js';

export class ApiError extends Error {
    constructor(status, title, detail, validationErrors = null) {
        super(detail || title || `HTTP ошибка ${status}`);
        this.name = 'ApiError';
        this.status = status;
        this.title = title;
        this.detail = detail;
        this.validationErrors = validationErrors;
    }
}

async function request(url, { method = 'GET', body = null, signal = null, silentErrors = false } = {}) {
    const headers = {
        Accept: 'application/json'
    };

    const fetchOptions = {
        method,
        headers,
        signal
    };

    if (body !== null) {
        headers['Content-Type'] = 'application/json';
        fetchOptions.body = JSON.stringify(body);
    }

    try {
        const response = await fetch(url, fetchOptions);

        if (response.status === 204) {
            return null;
        }

        const contentType = response.headers.get('content-type') || '';
        const isJson = contentType.includes('application/json') || contentType.includes('application/problem+json');
        const payload = isJson ? await response.json() : await response.text();

        if (!response.ok) {
            const apiError = parseProblemDetails(response.status, payload);
            if (!silentErrors) {
                showToast(apiError.message, 'error');
            }
            throw apiError;
        }

        return payload;
    } catch (error) {
        if (error.name === 'AbortError') {
            throw error;
        }

        if (error instanceof ApiError) {
            throw error;
        }

        const networkError = new ApiError(0, 'Ошибка сети', 'Не удалось связаться с сервером.');
        if (!silentErrors) {
            showToast(networkError.message, 'error');
        }
        throw networkError;
    }
}

function parseProblemDetails(status, payload) {
    if (payload && typeof payload === 'object') {
        let validationMessage = null;
        if (payload.errors && typeof payload.errors === 'object') {
            const messages = Object.values(payload.errors).flat().filter(Boolean);
            if (messages.length > 0) {
                validationMessage = messages.join(' ');
            }
        }

        const title = payload.title || `Ошибка ${status}`;
        const detail = validationMessage || payload.detail || payload.message || title;
        return new ApiError(status, title, detail, payload.errors || null);
    }

    return new ApiError(status, `Ошибка ${status}`, typeof payload === 'string' && payload ? payload : `HTTP ${status}`);
}

export const api = {
    system: {
        health: (signal) => request('/api/system/health', { signal, silentErrors: true })
    },
    profile: {
        get: (signal) => request('/api/profile', { signal }),
        update: (dto, signal) => request('/api/profile', { method: 'PUT', body: dto, signal, silentErrors: true }),
        getCategories: (signal) => request('/api/profile/categories', { signal })
    },
    habits: {
        getForDate: (dateIso, signal) => request(`/api/habits?date=${encodeURIComponent(dateIso)}`, { signal }),
        create: (dto, signal) => request('/api/habits', { method: 'POST', body: dto, signal, silentErrors: true }),
        remove: (id, signal) => request(`/api/habits/${id}`, { method: 'DELETE', signal }),
        toggle: (id, dateIso, signal) => request(`/api/habits/${id}/toggle?date=${encodeURIComponent(dateIso)}`, { method: 'POST', signal }),
        getCalendarSummary: (year, month, signal) => request(`/api/habits/calendar-summary?year=${year}&month=${month}`, { signal })
    },
    entertainment: {
        getForDate: (dateIso, signal) => request(`/api/entertainment?date=${encodeURIComponent(dateIso)}`, { signal }),
        drawTarot: (dateIso, signal) => request(`/api/entertainment/tarot/draw?date=${encodeURIComponent(dateIso)}`, { method: 'POST', signal }),
        resetTarot: (dateIso, signal) => request(`/api/entertainment/tarot/reset?date=${encodeURIComponent(dateIso)}`, { method: 'POST', signal }),
        rollDice: (dateIso, signal) => request(`/api/entertainment/dice/roll?date=${encodeURIComponent(dateIso)}`, { method: 'POST', signal })
    },
    news: {
        getFeed: (forceRefresh = false, signal = null) =>
            request(`/api/news?forceRefresh=${forceRefresh ? 'true' : 'false'}`, { signal, silentErrors: true }),
        sendFeedback: (dto, signal) => request('/api/news/feedback', { method: 'POST', body: dto, signal }),
        resetAdaptation: (signal) => request('/api/news/reset-adaptation', { method: 'POST', signal })
    }
};
```

---

### Шаг 6.2. Виджеты (ES6 Modules в `wwwroot/js/components/`)

Создай 5 модулей виджетов в папке `wwwroot/js/components/`:

#### 1. `wwwroot/js/components/profile.js`
```javascript
import { api } from '../api/client.js';
import { getLocalTodayIso, parseIsoDate, store } from '../state/store.js';
import { closeModal, escapeHtml, openModal, showToast } from './toasts.js';

let profileChangedCallback = null;
let selectedInterestsDraft = new Set();

export function initProfileModule({ onProfileUpdated } = {}) {
    profileChangedCallback = onProfileUpdated || null;

    store.subscribe('profile', renderProfile);

    const openButtons = [
        document.getElementById('btn-edit-profile'),
        document.getElementById('btn-header-profile')
    ];

    openButtons.forEach((btn) => {
        if (btn) btn.addEventListener('click', openProfileModal);
    });

    const form = document.getElementById('form-profile');
    if (form) {
        form.addEventListener('submit', handleProfileSubmit);
    }

    const interestsGrid = document.getElementById('modal-interests-grid');
    if (interestsGrid) {
        interestsGrid.addEventListener('click', (event) => {
            const chip = event.target.closest('.chip-option');
            if (!chip) return;
            const code = chip.dataset.code;
            if (!code) return;

            if (selectedInterestsDraft.has(code)) {
                selectedInterestsDraft.delete(code);
                chip.classList.remove('is-selected');
            } else {
                selectedInterestsDraft.add(code);
                chip.classList.add('is-selected');
            }
        });
    }
}

export async function loadProfile() {
    const profile = await api.profile.get();
    store.set('profile', profile);
    return profile;
}

function renderProfile(profile) {
    if (!profile) return;

    const avatarEl = document.getElementById('profile-avatar');
    const nameEl = document.getElementById('profile-name');
    const birthEl = document.getElementById('profile-birthdate');
    const ageYearsEl = document.getElementById('age-years');
    const ageMonthsEl = document.getElementById('age-months');
    const ageDaysEl = document.getElementById('age-days');
    const zodiacSymbolEl = document.getElementById('zodiac-symbol');
    const zodiacNameEl = document.getElementById('zodiac-name');
    const zodiacElementEl = document.getElementById('zodiac-element');
    const interestsEl = document.getElementById('profile-interests');

    const cleanName = (profile.displayName || 'П').trim();
    if (avatarEl) avatarEl.textContent = cleanName.charAt(0).toUpperCase() || 'П';
    if (nameEl) nameEl.textContent = cleanName;

    if (birthEl) {
        if (profile.birthDate) {
            const formatted = parseIsoDate(profile.birthDate).toLocaleDateString('ru-RU', {
                day: 'numeric',
                month: 'long',
                year: 'numeric'
            });
            birthEl.textContent = `Дата рождения: ${formatted}`;
        } else {
            birthEl.textContent = 'Дата рождения не указана';
        }
    }

    if (profile.age) {
        if (ageYearsEl) ageYearsEl.textContent = String(profile.age.years);
        if (ageMonthsEl) ageMonthsEl.textContent = String(profile.age.months);
        if (ageDaysEl) ageDaysEl.textContent = String(profile.age.days);
    } else {
        if (ageYearsEl) ageYearsEl.textContent = '—';
        if (ageMonthsEl) ageMonthsEl.textContent = '—';
        if (ageDaysEl) ageDaysEl.textContent = '—';
    }

    if (profile.zodiacSign) {
        if (zodiacSymbolEl) zodiacSymbolEl.textContent = profile.zodiacSymbol || '✨';
        if (zodiacNameEl) zodiacNameEl.textContent = profile.zodiacSign;
        if (zodiacElementEl) zodiacElementEl.textContent = `Стихия: ${profile.zodiacElement || 'Космос'}`;
    } else {
        if (zodiacSymbolEl) zodiacSymbolEl.textContent = '✨';
        if (zodiacNameEl) zodiacNameEl.textContent = 'Знак не определен';
        if (zodiacElementEl) zodiacElementEl.textContent = 'Укажите дату рождения';
    }

    if (interestsEl) {
        const selected = (profile.availableCategories || []).filter((c) => c.isSelected);
        if (selected.length === 0) {
            interestsEl.innerHTML = `<span class="card-subtitle">Интересы не выбраны — нажмите «Настроить», чтобы персонализировать новости.</span>`;
        } else {
            interestsEl.innerHTML = selected
                .map((cat) => `<span class="interest-tag">${escapeHtml(cat.icon)} ${escapeHtml(cat.displayName)}</span>`)
                .join('');
        }
    }
}

function openProfileModal() {
    const profile = store.getState().profile;
    const nameInput = document.getElementById('input-display-name');
    const birthInput = document.getElementById('input-birth-date');
    const errorBox = document.getElementById('profile-form-error');
    const grid = document.getElementById('modal-interests-grid');

    if (errorBox) errorBox.hidden = true;

    const todayIso = getLocalTodayIso();
    if (birthInput) {
        birthInput.max = todayIso;
        birthInput.min = '1900-01-01';
    }

    if (profile) {
        if (nameInput) nameInput.value = profile.displayName || '';
        if (birthInput) birthInput.value = profile.birthDate || '';
        selectedInterestsDraft = new Set(profile.interests || []);

        if (grid) {
            grid.innerHTML = (profile.availableCategories || [])
                .map((cat) => {
                    const isSelected = selectedInterestsDraft.has(cat.code);
                    return `
                        <button type="button"
                                class="chip-option ${isSelected ? 'is-selected' : ''}"
                                data-code="${escapeHtml(cat.code)}">
                            ${escapeHtml(cat.icon)} ${escapeHtml(cat.displayName)}
                        </button>`;
                })
                .join('');
        }
    }

    openModal('modal-profile');
}

async function handleProfileSubmit(event) {
    event.preventDefault();

    const nameInput = document.getElementById('input-display-name');
    const birthInput = document.getElementById('input-birth-date');
    const errorBox = document.getElementById('profile-form-error');
    const saveBtn = document.getElementById('btn-save-profile');

    const displayName = (nameInput?.value || '').trim();
    const birthDate = birthInput?.value ? birthInput.value : null;

    if (!displayName) {
        showProfileError(errorBox, 'Введите ваше имя.');
        return;
    }

    if (birthDate) {
        const todayIso = getLocalTodayIso();
        if (birthDate > todayIso) {
            showProfileError(errorBox, 'Дата рождения не может быть в будущем.');
            return;
        }
        if (birthDate < '1900-01-01') {
            showProfileError(errorBox, 'Дата рождения не может быть раньше 01.01.1900.');
            return;
        }
    }

    if (errorBox) errorBox.hidden = true;
    if (saveBtn) saveBtn.disabled = true;

    try {
        const updated = await api.profile.update({
            displayName,
            birthDate,
            interests: Array.from(selectedInterestsDraft)
        });

        store.set('profile', updated);
        closeModal('modal-profile');
        showToast('Профиль и интересы обновлены', 'success');

        if (profileChangedCallback) {
            await profileChangedCallback(updated);
        }
    } catch (err) {
        showProfileError(errorBox, err.message);
    } finally {
        if (saveBtn) saveBtn.disabled = false;
    }
}

function showProfileError(errorBox, message) {
    if (!errorBox) return;
    errorBox.textContent = message;
    errorBox.hidden = false;
}
```

#### 2. `wwwroot/js/components/calendar.js`
```javascript
import { api } from '../api/client.js';
import { formatIsoDate, getLocalTodayIso, store } from '../state/store.js';

let summaryAbortController = null;

export function initCalendarModule() {
    const prevBtn = document.getElementById('btn-cal-prev');
    const nextBtn = document.getElementById('btn-cal-next');
    const todayBtn = document.getElementById('btn-cal-today');
    const grid = document.getElementById('calendar-grid');

    if (prevBtn) prevBtn.addEventListener('click', () => shiftMonth(-1));
    if (nextBtn) nextBtn.addEventListener('click', () => shiftMonth(1));
    if (todayBtn) {
        todayBtn.addEventListener('click', () => {
            const today = new Date();
            store.setCalendarMonth(today.getFullYear(), today.getMonth() + 1);
            store.setSelectedDate(formatIsoDate(today));
        });
    }

    if (grid) {
        grid.addEventListener('click', (event) => {
            const dayBtn = event.target.closest('.cal-day[data-date]');
            if (!dayBtn) return;
            store.setSelectedDate(dayBtn.dataset.date);
        });
    }

    store.subscribe('selectedDate', () => renderCalendar());
    store.subscribe('monthSummary', () => renderCalendar());
    store.subscribe('calendarMonth', ({ year, month }) => {
        renderCalendar();
        loadMonthSummary(year, month);
    });

    renderCalendar();
}

export async function loadMonthSummary(year = null, month = null) {
    const state = store.getState();
    const targetYear = year ?? state.calendarYear;
    const targetMonth = month ?? state.calendarMonth;

    if (summaryAbortController) {
        summaryAbortController.abort();
    }
    summaryAbortController = new AbortController();

    try {
        const summary = await api.habits.getCalendarSummary(
            targetYear,
            targetMonth,
            summaryAbortController.signal
        );
        store.set('monthSummary', summary);
    } catch (error) {
        if (error.name !== 'AbortError') {
            console.error('Не удалось загрузить сводку календаря:', error);
        }
    }
}

function shiftMonth(delta) {
    const { calendarYear, calendarMonth } = store.getState();
    const date = new Date(calendarYear, calendarMonth - 1 + delta, 1);
    store.setCalendarMonth(date.getFullYear(), date.getMonth() + 1);
}

function renderCalendar() {
    const monthLabel = document.getElementById('calendar-month-label');
    const grid = document.getElementById('calendar-grid');
    if (!grid) return;

    const { calendarYear, calendarMonth, selectedDate, monthSummary } = store.getState();
    const todayIso = getLocalTodayIso();

    const firstOfMonth = new Date(calendarYear, calendarMonth - 1, 1);
    if (monthLabel) {
        monthLabel.textContent = firstOfMonth.toLocaleDateString('ru-RU', {
            month: 'long',
            year: 'numeric'
        });
    }

    // Понедельник = 0 ... Воскресенье = 6
    const startWeekday = (firstOfMonth.getDay() + 6) % 7;
    const daysInMonth = new Date(calendarYear, calendarMonth, 0).getDate();

    const activityMap = new Map();
    if (monthSummary && monthSummary.year === calendarYear && monthSummary.month === calendarMonth) {
        (monthSummary.days || []).forEach((d) => activityMap.set(d.date, d));
    }

    const totalCells = Math.ceil((startWeekday + daysInMonth) / 7) * 7;
    const fragment = document.createDocumentFragment();

    for (let cellIndex = 0; cellIndex < totalCells; cellIndex++) {
        const dayOffset = cellIndex - startWeekday;
        const cellDate = new Date(calendarYear, calendarMonth - 1, 1 + dayOffset);
        const iso = formatIsoDate(cellDate);
        const isOutside = cellDate.getMonth() !== calendarMonth - 1;
        const isToday = iso === todayIso;
        const isSelected = iso === selectedDate;
        const activity = activityMap.get(iso);

        const btn = document.createElement('button');
        btn.type = 'button';
        btn.className = 'cal-day';
        btn.dataset.date = iso;
        btn.setAttribute('role', 'gridcell');
        btn.setAttribute('aria-selected', isSelected ? 'true' : 'false');

        if (isOutside) btn.classList.add('cal-day--outside');
        if (isToday) btn.classList.add('cal-day--today');
        if (isSelected) btn.classList.add('cal-day--selected');

        const dayNum = document.createElement('span');
        dayNum.textContent = String(cellDate.getDate());
        btn.appendChild(dayNum);

        if (activity && activity.completedCount > 0) {
            const dot = document.createElement('span');
            dot.className = 'cal-day-dot';
            btn.title = `Выполнено: ${activity.completedCount} из ${activity.totalActiveHabits}`;
            btn.appendChild(dot);
        }

        fragment.appendChild(btn);
    }

    grid.replaceChildren(fragment);
}
```

#### 3. `wwwroot/js/components/habits.js`
```javascript
import { api } from '../api/client.js';
import { formatDisplayDate, store } from '../state/store.js';
import {
    closeModal,
    escapeHtml,
    openModal,
    refreshIcons,
    sanitizeHexColor,
    showToast
} from './toasts.js';

let habitsAbortController = null;
let habitsChangedCallback = null;
let selectedIcon = '✨';
let selectedColor = '#6366F1';

export function initHabitsModule({ onHabitsChanged } = {}) {
    habitsChangedCallback = onHabitsChanged || null;

    store.subscribe('habitsBoard', renderHabitsBoard);

    const openButtons = [
        document.getElementById('btn-add-habit'),
        document.getElementById('btn-empty-add-habit')
    ];

    openButtons.forEach((btn) => {
        if (btn) btn.addEventListener('click', openCreateHabitModal);
    });

    const habitsList = document.getElementById('habits-list');
    if (habitsList) {
        habitsList.addEventListener('click', handleHabitListClick);
    }

    const iconPicker = document.getElementById('habit-icon-picker');
    if (iconPicker) {
        iconPicker.addEventListener('click', (event) => {
            const chip = event.target.closest('[data-icon]');
            if (!chip) return;
            selectedIcon = chip.dataset.icon || '✨';
            iconPicker.querySelectorAll('.chip-option').forEach((el) => {
                el.classList.toggle('is-selected', el === chip);
            });
        });
    }

    const colorPicker = document.getElementById('habit-color-picker');
    if (colorPicker) {
        colorPicker.addEventListener('click', (event) => {
            const swatch = event.target.closest('[data-color]');
            if (!swatch) return;
            selectedColor = swatch.dataset.color || '#6366F1';
            colorPicker.querySelectorAll('.color-swatch').forEach((el) => {
                el.classList.toggle('is-selected', el === swatch);
            });
        });
    }

    const form = document.getElementById('form-habit');
    if (form) {
        form.addEventListener('submit', handleCreateHabitSubmit);
    }
}

export async function loadHabitsForDate(dateIso = store.getState().selectedDate, showSkeleton = true) {
    if (habitsAbortController) {
        habitsAbortController.abort();
    }
    habitsAbortController = new AbortController();

    const skeleton = document.getElementById('habits-skeleton');
    const emptyState = document.getElementById('habits-empty');
    const list = document.getElementById('habits-list');

    if (showSkeleton && skeleton && list && emptyState) {
        skeleton.hidden = false;
        list.hidden = true;
        emptyState.hidden = true;
    }

    try {
        const board = await api.habits.getForDate(dateIso, habitsAbortController.signal);
        store.set('habitsBoard', board);
        return board;
    } catch (error) {
        if (error.name !== 'AbortError') {
            if (skeleton) skeleton.hidden = true;
            if (list) list.hidden = false;
        }
        return null;
    }
}

function renderHabitsBoard(board) {
    if (!board) return;

    const dateLabel = document.getElementById('habits-selected-date-label');
    const progressText = document.getElementById('habits-progress-text');
    const progressBar = document.getElementById('habits-progressbar');
    const progressFill = document.getElementById('habits-progress-fill');
    const skeleton = document.getElementById('habits-skeleton');
    const emptyState = document.getElementById('habits-empty');
    const list = document.getElementById('habits-list');

    if (skeleton) skeleton.hidden = true;
    if (dateLabel) dateLabel.textContent = formatDisplayDate(board.date);
    if (progressText) {
        progressText.textContent = `${board.completedCount} / ${board.totalCount} (${board.completionPercent}%)`;
    }
    if (progressBar) {
        progressBar.setAttribute('aria-valuenow', String(board.completionPercent));
    }
    if (progressFill) {
        progressFill.style.width = `${board.completionPercent}%`;
    }

    if (!list || !emptyState) return;

    if (!board.habits || board.habits.length === 0) {
        list.hidden = true;
        list.innerHTML = '';
        emptyState.hidden = false;
        refreshIcons();
        return;
    }

    emptyState.hidden = true;
    list.hidden = false;

    list.innerHTML = board.habits.map((habit) => {
        const safeColor = sanitizeHexColor(habit.color);
        const completedClass = habit.isCompleted ? 'is-completed' : '';
        const descHtml = habit.description
            ? `<div class="habit-desc">${escapeHtml(habit.description)}</div>`
            : '';

        return `
            <article class="habit-item ${completedClass}" data-habit-id="${habit.habitId}" style="border-left: 3px solid ${safeColor};">
                <div class="habit-main">
                    <button type="button"
                            class="habit-checkbox"
                            data-action="toggle"
                            aria-label="Отметить привычку ${escapeHtml(habit.title)}"
                            aria-pressed="${habit.isCompleted ? 'true' : 'false'}">
                        <i data-lucide="check" width="14" height="14"></i>
                    </button>
                    <div class="habit-icon-pill">${escapeHtml(habit.icon)}</div>
                    <div class="habit-text">
                        <div class="habit-title">${escapeHtml(habit.title)}</div>
                        ${descHtml}
                    </div>
                </div>
                <div class="habit-meta-actions">
                    <span class="streak-badge tabular-nums" title="Лучшая серия: ${habit.bestStreak} дн.">
                        🔥 ${habit.currentStreak} дн.
                    </span>
                    <button type="button"
                            class="btn btn-danger-ghost"
                            data-action="delete"
                            aria-label="Удалить привычку ${escapeHtml(habit.title)}">
                        <i data-lucide="trash-2" width="15" height="15"></i>
                    </button>
                </div>
            </article>
        `;
    }).join('');

    refreshIcons();
}

async function handleHabitListClick(event) {
    const actionBtn = event.target.closest('[data-action]');
    if (!actionBtn) return;

    const itemEl = actionBtn.closest('[data-habit-id]');
    if (!itemEl) return;

    const habitId = Number(itemEl.dataset.habitId);
    const action = actionBtn.dataset.action;
    const { selectedDate } = store.getState();

    if (action === 'toggle') {
        actionBtn.disabled = true;
        try {
            const result = await api.habits.toggle(habitId, selectedDate);
            if (result) {
                await loadHabitsForDate(selectedDate, false);
                if (habitsChangedCallback) {
                    await habitsChangedCallback();
                }
                if (result.isCompleted) {
                    showToast(`Выполнено! Серия: ${result.currentStreak} дн.`, 'success');
                }
            }
        } catch {
            // Ошибка уже показана через ApiClient
        } finally {
            actionBtn.disabled = false;
        }
    }

    if (action === 'delete') {
        const title = itemEl.querySelector('.habit-title')?.textContent || 'привычку';
        if (!window.confirm(`Удалить привычку «${title}»?`)) return;

        actionBtn.disabled = true;
        try {
            await api.habits.remove(habitId);
            showToast('Привычка удалена', 'info');
            await loadHabitsForDate(selectedDate, false);
            if (habitsChangedCallback) {
                await habitsChangedCallback();
            }
        } finally {
            actionBtn.disabled = false;
        }
    }
}

function openCreateHabitModal() {
    const form = document.getElementById('form-habit');
    const errorBox = document.getElementById('habit-form-error');
    if (form) form.reset();
    if (errorBox) errorBox.hidden = true;

    selectedIcon = '✨';
    selectedColor = '#6366F1';

    document.querySelectorAll('#habit-icon-picker .chip-option').forEach((el) => {
        el.classList.toggle('is-selected', el.dataset.icon === selectedIcon);
    });
    document.querySelectorAll('#habit-color-picker .color-swatch').forEach((el) => {
        el.classList.toggle('is-selected', el.dataset.color === selectedColor);
    });

    openModal('modal-habit');
}

async function handleCreateHabitSubmit(event) {
    event.preventDefault();

    const titleInput = document.getElementById('input-habit-title');
    const descInput = document.getElementById('input-habit-desc');
    const errorBox = document.getElementById('habit-form-error');
    const saveBtn = document.getElementById('btn-save-habit');

    const title = (titleInput?.value || '').trim();
    const description = (descInput?.value || '').trim();

    if (!title) {
        if (errorBox) {
            errorBox.textContent = 'Введите название привычки.';
            errorBox.hidden = false;
        }
        return;
    }

    if (errorBox) errorBox.hidden = true;
    if (saveBtn) saveBtn.disabled = true;

    try {
        await api.habits.create({
            title,
            description: description || null,
            icon: selectedIcon,
            color: selectedColor
        });

        closeModal('modal-habit');
        showToast('Новая привычка добавлена', 'success');

        await loadHabitsForDate(store.getState().selectedDate, false);
        if (habitsChangedCallback) {
            await habitsChangedCallback();
        }
    } catch (err) {
        if (errorBox) {
            errorBox.textContent = err.message;
            errorBox.hidden = false;
        }
    } finally {
        if (saveBtn) saveBtn.disabled = false;
    }
}
```

#### 4. `wwwroot/js/components/entertainment.js`
```javascript
import { api } from '../api/client.js';
import { store } from '../state/store.js';
import { showToast } from './toasts.js';

let entertainmentAbortController = null;

const DICE_INTERPRETATIONS = {
    1: 'Выпала 1 — время сделать паузу и проверить базовые вещи.',
    2: 'Выпала 2 — стоит рассмотреть альтернативу или посоветоваться.',
    3: 'Выпала 3 — нейтральный баланс: действуйте осторожно, но уверенно.',
    4: 'Выпала 4 — устойчивый результат, фундамент надежен.',
    5: 'Выпала 5 — отличный импульс! Инициатива принесет плоды.',
    6: 'Выпала 6 — максимальная удача для смелого шага!'
};

export function initEntertainmentModule() {
    store.subscribe('entertainment', renderEntertainment);

    const drawBtn = document.getElementById('btn-draw-tarot');
    const resetBtn = document.getElementById('btn-reset-tarot');
    const rollBtn = document.getElementById('btn-roll-dice');

    if (drawBtn) drawBtn.addEventListener('click', handleDrawTarot);
    if (resetBtn) resetBtn.addEventListener('click', handleResetTarot);
    if (rollBtn) rollBtn.addEventListener('click', handleRollDice);
}

export async function loadEntertainmentForDate(dateIso = store.getState().selectedDate) {
    if (entertainmentAbortController) {
        entertainmentAbortController.abort();
    }
    entertainmentAbortController = new AbortController();

    try {
        const data = await api.entertainment.getForDate(dateIso, entertainmentAbortController.signal);
        store.set('entertainment', data);
        return data;
    } catch (error) {
        if (error.name !== 'AbortError') {
            console.error('Ошибка загрузки блока развлечений:', error);
        }
        return null;
    }
}

function renderEntertainment(data) {
    if (!data) return;

    const focusEl = document.getElementById('affirmation-focus');
    const affirmationEl = document.getElementById('affirmation-text');
    const zodiacTagEl = document.getElementById('horoscope-zodiac-tag');
    const horoscopeEl = document.getElementById('horoscope-text');

    if (focusEl) focusEl.textContent = data.affirmationFocusArea || 'Настрой дня';
    if (affirmationEl) affirmationEl.textContent = `«${data.affirmationText}»`;
    if (zodiacTagEl) zodiacTagEl.textContent = data.zodiacSign || 'Астро';
    if (horoscopeEl) horoscopeEl.textContent = data.horoscopeText;

    const tarotCardEl = document.getElementById('tarot-card');
    if (data.tarotCard && data.isTarotLocked) {
        populateTarotFront(data.tarotCard);
        if (tarotCardEl) tarotCardEl.classList.add('is-flipped');
    } else {
        if (tarotCardEl) tarotCardEl.classList.remove('is-flipped');
    }

    const diceCube = document.getElementById('dice-cube');
    const diceValEl = document.getElementById('dice-result-value');
    const diceInterpEl = document.getElementById('dice-interpretation');

    if (data.diceRollValue) {
        if (diceCube) diceCube.dataset.value = String(data.diceRollValue);
        if (diceValEl) diceValEl.textContent = `Грань: ${data.diceRollValue}`;
        if (diceInterpEl) {
            diceInterpEl.textContent = DICE_INTERPRETATIONS[data.diceRollValue] || `Выпало число ${data.diceRollValue}`;
        }
    } else {
        if (diceCube) diceCube.dataset.value = '5';
        if (diceValEl) diceValEl.textContent = 'Грань: —';
        if (diceInterpEl) diceInterpEl.textContent = 'Бросьте кубик для случайного решения дня.';
    }
}

function populateTarotFront(card) {
    const arcanaEl = document.getElementById('tarot-arcana');
    const symbolEl = document.getElementById('tarot-symbol');
    const nameEl = document.getElementById('tarot-name');
    const keywordsEl = document.getElementById('tarot-keywords');
    const meaningEl = document.getElementById('tarot-meaning');
    const adviceEl = document.getElementById('tarot-advice');

    if (arcanaEl) {
        arcanaEl.textContent = card.arcanaNumber !== null && card.arcanaNumber !== undefined
            ? `Аркан ${toRoman(card.arcanaNumber)}`
            : 'Старший Аркан';
    }
    if (symbolEl) symbolEl.textContent = card.symbol || '🃏';
    if (nameEl) nameEl.textContent = card.name || '';
    if (keywordsEl) keywordsEl.textContent = card.keywords || '';
    if (meaningEl) meaningEl.textContent = card.meaning || '';
    if (adviceEl) adviceEl.textContent = card.advice ? `Совет: ${card.advice}` : '';
}

async function handleDrawTarot() {
    const drawBtn = document.getElementById('btn-draw-tarot');
    const tarotCardEl = document.getElementById('tarot-card');
    const { selectedDate } = store.getState();

    if (drawBtn) drawBtn.disabled = true;
    try {
        const res = await api.entertainment.drawTarot(selectedDate);
        if (res.tarotCard) {
            populateTarotFront(res.tarotCard);
        }
        if (tarotCardEl) {
            tarotCardEl.classList.add('is-flipped');
        }
        showToast(res.message, res.success ? 'success' : 'info');
    } finally {
        if (drawBtn) drawBtn.disabled = false;
    }
}

async function handleResetTarot() {
    const resetBtn = document.getElementById('btn-reset-tarot');
    const tarotCardEl = document.getElementById('tarot-card');
    const { selectedDate } = store.getState();

    if (resetBtn) resetBtn.disabled = true;
    try {
        const updated = await api.entertainment.resetTarot(selectedDate);
        if (tarotCardEl) {
            tarotCardEl.classList.remove('is-flipped');
        }
        store.set('entertainment', updated);
        showToast('Карта дня сброшена — можно вытянуть новую', 'info');
    } finally {
        if (resetBtn) resetBtn.disabled = false;
    }
}

async function handleRollDice() {
    const rollBtn = document.getElementById('btn-roll-dice');
    const diceCube = document.getElementById('dice-cube');
    const diceValEl = document.getElementById('dice-result-value');
    const diceInterpEl = document.getElementById('dice-interpretation');
    const { selectedDate } = store.getState();

    if (rollBtn) rollBtn.disabled = true;
    if (diceCube) diceCube.classList.add('is-rolling');
    if (diceInterpEl) diceInterpEl.textContent = 'Кубик в воздухе...';

    try {
        const [result] = await Promise.all([
            api.entertainment.rollDice(selectedDate),
            new Promise((resolve) => window.setTimeout(resolve, 650))
        ]);

        if (diceCube) {
            diceCube.classList.remove('is-rolling');
            void diceCube.offsetWidth;
            diceCube.dataset.value = String(result.value);
        }

        if (diceValEl) diceValEl.textContent = `Грань: ${result.value}`;
        if (diceInterpEl) diceInterpEl.textContent = result.interpretation;

        showToast(`На кубике выпало: ${result.value}`, 'success');
    } catch {
        if (diceCube) diceCube.classList.remove('is-rolling');
    } finally {
        if (rollBtn) rollBtn.disabled = false;
    }
}

function toRoman(num) {
    if (num === 0) return '0';
    const numerals = [
        [20, 'XX'], [10, 'X'], [9, 'IX'], [5, 'V'], [4, 'IV'], [1, 'I']
    ];
    let n = num;
    let out = '';
    for (const [val, sym] of numerals) {
        while (n >= val) {
            out += sym;
            n -= val;
        }
    }
    return out;
}
```

#### 5. `wwwroot/js/components/news.js`
```javascript
import { api } from '../api/client.js';
import { formatRelativeTime, store } from '../state/store.js';
import {
    escapeHtml,
    openModal,
    refreshIcons,
    sanitizeHttpUrl,
    showToast
} from './toasts.js';

let newsAbortController = null;
let adaptationResetCallback = null;
const expandedExplainSet = new Set();

export function initNewsModule({ onAdaptationReset } = {}) {
    adaptationResetCallback = onAdaptationReset || null;

    store.subscribe('newsFeed', renderNewsFeed);

    const refreshBtn = document.getElementById('btn-refresh-news');
    const retryBtn = document.getElementById('btn-news-retry');
    const emptyRetryBtn = document.getElementById('btn-news-empty-retry');
    const viewWeightsBtn = document.getElementById('btn-view-weights');
    const resetWeightsBtn = document.getElementById('btn-modal-reset-weights');
    const newsList = document.getElementById('news-list');

    if (refreshBtn) refreshBtn.addEventListener('click', () => loadNewsFeed(true));
    if (retryBtn) retryBtn.addEventListener('click', () => loadNewsFeed(true));
    if (emptyRetryBtn) emptyRetryBtn.addEventListener('click', () => loadNewsFeed(true));

    if (viewWeightsBtn) {
        viewWeightsBtn.addEventListener('click', () => {
            renderWeightsModal();
            openModal('modal-weights');
        });
    }

    if (resetWeightsBtn) {
        resetWeightsBtn.addEventListener('click', handleResetAdaptation);
    }

    if (newsList) {
        newsList.addEventListener('click', handleNewsListClick);
    }
}

export async function loadNewsFeed(forceRefresh = false) {
    if (newsAbortController) {
        newsAbortController.abort();
    }
    newsAbortController = new AbortController();

    const skeleton = document.getElementById('news-skeleton');
    const emptyState = document.getElementById('news-empty');
    const list = document.getElementById('news-list');
    const alertBanner = document.getElementById('news-alert-banner');
    const refreshBtn = document.getElementById('btn-refresh-news');

    const hasExistingItems = Boolean(store.getState().newsFeed?.items?.length);
    if (!hasExistingItems || forceRefresh) {
        if (skeleton) skeleton.hidden = false;
        if (list) list.hidden = true;
        if (emptyState) emptyState.hidden = true;
    }

    if (alertBanner) alertBanner.hidden = true;
    if (refreshBtn) refreshBtn.disabled = true;

    try {
        const feed = await api.news.getFeed(forceRefresh, newsAbortController.signal);
        store.set('newsFeed', feed);
        if (forceRefresh) {
            showToast('Лента новостей обновлена', 'success');
        }
        return feed;
    } catch (error) {
        if (error.name !== 'AbortError') {
            renderNetworkErrorState(error.message);
        }
        return null;
    } finally {
        if (refreshBtn) refreshBtn.disabled = false;
    }
}

function renderNetworkErrorState(message) {
    const skeleton = document.getElementById('news-skeleton');
    const emptyState = document.getElementById('news-empty');
    const list = document.getElementById('news-list');
    const alertBanner = document.getElementById('news-alert-banner');
    const alertText = document.getElementById('news-alert-text');
    const badge = document.getElementById('news-source-badge');

    if (skeleton) skeleton.hidden = true;

    if (badge) {
        badge.className = 'pill pill--error';
        badge.innerHTML = `<span class="status-dot"></span><span>Ошибка сети</span>`;
    }

    if (alertBanner && alertText) {
        alertBanner.classList.add('is-error');
        alertText.textContent = message || 'Не удалось загрузить ленту новостей.';
        alertBanner.hidden = false;
    }

    if (!store.getState().newsFeed?.items?.length) {
        if (list) list.hidden = true;
        if (emptyState) emptyState.hidden = false;
    } else if (list) {
        list.hidden = false;
    }

    refreshIcons();
}

function renderNewsFeed(feed) {
    if (!feed) return;

    const skeleton = document.getElementById('news-skeleton');
    const emptyState = document.getElementById('news-empty');
    const list = document.getElementById('news-list');
    const alertBanner = document.getElementById('news-alert-banner');
    const alertText = document.getElementById('news-alert-text');
    const badge = document.getElementById('news-source-badge');

    if (skeleton) skeleton.hidden = true;

    // Статус источника
    if (badge) {
        if (feed.isDegraded && feed.items.length === 0) {
            badge.className = 'pill pill--error';
            badge.innerHTML = `<span class="status-dot"></span><span>Нет связи</span>`;
        } else if (feed.isDegraded) {
            badge.className = 'pill pill--warn';
            badge.innerHTML = `<span class="status-dot"></span><span>Частичный сбой</span>`;
        } else if (feed.isFromCache) {
            badge.className = 'pill pill--indigo';
            badge.innerHTML = `<span class="status-dot"></span><span>Кеш RSS</span>`;
        } else {
            badge.className = 'pill pill--live';
            badge.innerHTML = `<span class="status-dot"></span><span>RSS Live</span>`;
        }
    }

    // Graceful Degradation баннер
    if (alertBanner && alertText) {
        if (feed.isDegraded && feed.statusMessage) {
            alertBanner.classList.toggle('is-error', feed.items.length === 0);
            alertText.textContent = feed.statusMessage;
            alertBanner.hidden = false;
        } else {
            alertBanner.hidden = true;
        }
    }

    if (!list || !emptyState) return;

    if (!feed.items || feed.items.length === 0) {
        list.hidden = true;
        list.innerHTML = '';
        emptyState.hidden = false;
        refreshIcons();
        return;
    }

    emptyState.hidden = true;
    list.hidden = false;

    const categoryIcons = getCategoryIconMap();

    list.innerHTML = feed.items.map((item) => {
        const icon = categoryIcons.get(item.category) || '📰';
        const safeUrl = sanitizeHttpUrl(item.url);
        const isExpanded = expandedExplainSet.has(item.articleHash);
        const isLiked = item.userFeedback === 'Like';
        const isDisliked = item.userFeedback === 'Dislike';
        const details = item.explainDetails;

        return `
            <article class="news-card"
                     data-hash="${escapeHtml(item.articleHash)}"
                     data-url="${escapeHtml(safeUrl)}"
                     data-title="${escapeHtml(item.title)}"
                     data-category="${escapeHtml(item.category)}">
                <div class="news-card-top">
                    <div class="news-meta-left">
                        <span class="pill pill--indigo">${escapeHtml(icon)} ${escapeHtml(item.categoryDisplayName)}</span>
                        <span class="news-source">${escapeHtml(item.sourceName)}</span>
                        <span>• ${escapeHtml(formatRelativeTime(item.publishedAtUtc))}</span>
                    </div>
                    <span class="news-score-pill tabular-nums" title="Итоговый скор релевантности">
                        ⚡ ${Number(item.relevanceScore).toFixed(2)}
                    </span>
                </div>

                <a href="${escapeHtml(safeUrl)}"
                   target="_blank"
                   rel="noopener noreferrer"
                   class="news-title-link">
                    ${escapeHtml(item.title)}
                </a>

                ${item.summary ? `<p class="news-summary">${escapeHtml(item.summary)}</p>` : ''}

                <div class="news-card-footer">
                    <button type="button"
                            class="explain-toggle-btn"
                            data-action="toggle-explain"
                            aria-expanded="${isExpanded ? 'true' : 'false'}">
                        <i data-lucide="brain-circuit" width="14" height="14"></i>
                        <span>Почему это показано мне?</span>
                    </button>

                    <div class="feedback-group">
                        <button type="button"
                                class="feedback-btn feedback-btn--like ${isLiked ? 'is-active' : ''}"
                                data-action="like"
                                aria-pressed="${isLiked ? 'true' : 'false'}">
                            <i data-lucide="thumbs-up" width="13" height="13"></i>
                            <span>Интересно</span>
                        </button>
                        <button type="button"
                                class="feedback-btn feedback-btn--dislike ${isDisliked ? 'is-active' : ''}"
                                data-action="dislike"
                                aria-pressed="${isDisliked ? 'true' : 'false'}">
                            <i data-lucide="thumbs-down" width="13" height="13"></i>
                            <span>Не интересно</span>
                        </button>
                    </div>
                </div>

                <div class="explain-drawer" ${isExpanded ? '' : 'hidden'}>
                    <div>${escapeHtml(item.explainReason)}</div>
                    <div class="explain-metrics tabular-nums">
                        <span>Вес категории: ${Number(details.categoryWeight).toFixed(2)}</span>
                        <span>• Свежесть: +${Number(details.freshnessBonus).toFixed(2)}</span>
                        <span>• Лайков в теме: ${details.likesCountInCategory}</span>
                        <span>• Дизлайков: ${details.dislikesCountInCategory}</span>
                    </div>
                </div>
            </article>
        `;
    }).join('');

    refreshIcons();
}

async function handleNewsListClick(event) {
    const actionBtn = event.target.closest('[data-action]');
    if (!actionBtn) return;

    const card = actionBtn.closest('.news-card');
    if (!card) return;

    const action = actionBtn.dataset.action;
    const hash = card.dataset.hash;

    if (action === 'toggle-explain') {
        const drawer = card.querySelector('.explain-drawer');
        if (!drawer) return;

        const willOpen = drawer.hidden;
        drawer.hidden = !willOpen;
        actionBtn.setAttribute('aria-expanded', willOpen ? 'true' : 'false');

        if (willOpen) {
            expandedExplainSet.add(hash);
        } else {
            expandedExplainSet.delete(hash);
        }
        return;
    }

    if (action === 'like' || action === 'dislike') {
        const feedbackType = action === 'like' ? 'Like' : 'Dislike';
        const articleUrl = card.dataset.url;
        const articleTitle = card.dataset.title;
        const category = card.dataset.category;

        const likeBtn = card.querySelector('[data-action="like"]');
        const dislikeBtn = card.querySelector('[data-action="dislike"]');
        if (likeBtn) {
            likeBtn.classList.toggle('is-active', feedbackType === 'Like');
            likeBtn.setAttribute('aria-pressed', feedbackType === 'Like' ? 'true' : 'false');
            likeBtn.disabled = true;
        }
        if (dislikeBtn) {
            dislikeBtn.classList.toggle('is-active', feedbackType === 'Dislike');
            dislikeBtn.setAttribute('aria-pressed', feedbackType === 'Dislike' ? 'true' : 'false');
            dislikeBtn.disabled = true;
        }

        try {
            const result = await api.news.sendFeedback({
                articleUrl,
                articleTitle,
                category,
                feedbackType
            });

            showToast(result.message, 'success');
            await loadNewsFeed(false);

            if (adaptationResetCallback) {
                await adaptationResetCallback();
            }
        } catch {
            await loadNewsFeed(false);
        }
    }
}

function renderWeightsModal() {
    const container = document.getElementById('weights-list');
    if (!container) return;

    const { profile, newsFeed } = store.getState();
    const categories = profile?.availableCategories || [];
    const weights = newsFeed?.categoryWeights || profile?.categoryWeights || {};

    if (categories.length === 0) {
        container.innerHTML = `<p class="card-subtitle">Данные категорий загружаются...</p>`;
        return;
    }

    const maxScale = Math.max(2.5, ...Object.values(weights).map(Number));

    container.innerHTML = categories.map((cat) => {
        const weight = Number(weights[cat.code] ?? cat.currentWeight ?? 1.0);
        const deltaPct = Math.round((weight - 1.0) * 100);
        const deltaText = deltaPct > 0 ? `+${deltaPct}%` : `${deltaPct}%`;
        const fillPercent = Math.min(100, Math.max(4, Math.round((weight / maxScale) * 100)));

        return `
            <div class="weight-row">
                <div class="weight-row-top">
                    <span>${escapeHtml(cat.icon)} ${escapeHtml(cat.displayName)}</span>
                    <span class="tabular-nums">${weight.toFixed(2)} (${deltaText})</span>
                </div>
                <div class="weight-bar-track">
                    <div class="weight-bar-fill" style="width: ${fillPercent}%;"></div>
                </div>
            </div>
        `;
    }).join('');
}

async function handleResetAdaptation() {
    const resetBtn = document.getElementById('btn-modal-reset-weights');
    if (resetBtn) resetBtn.disabled = true;

    try {
        const res = await api.news.resetAdaptation();
        showToast(res.message || 'Веса сброшены к базовым интересам', 'info');

        if (adaptationResetCallback) {
            await adaptationResetCallback();
        }
        await loadNewsFeed(false);
        renderWeightsModal();
    } finally {
        if (resetBtn) resetBtn.disabled = false;
    }
}

function getCategoryIconMap() {
    const map = new Map();
    const categories = store.getState().profile?.availableCategories || [];
    categories.forEach((cat) => map.set(cat.code, cat.icon));
    return map;
}
```

---

### Шаг 6.3. Корневой оркестратор `wwwroot/js/app.js`

Создай файл `wwwroot/js/app.js`:

```javascript
import { api } from './api/client.js';
import { initCalendarModule, loadMonthSummary } from './components/calendar.js';
import { initEntertainmentModule, loadEntertainmentForDate } from './components/entertainment.js';
import { initHabitsModule, loadHabitsForDate } from './components/habits.js';
import { initNewsModule, loadNewsFeed } from './components/news.js';
import { initProfileModule, loadProfile } from './components/profile.js';
import { initTheme } from './components/theme.js';
import { initModalCloseDelegation, refreshIcons } from './components/toasts.js';
import { store } from './state/store.js';

async function bootstrap() {
    initTheme();
    initModalCloseDelegation();
    renderHeaderDate();

    initProfileModule({
        onProfileUpdated: async () => {
            const { selectedDate } = store.getState();
            await Promise.all([
                loadEntertainmentForDate(selectedDate),
                loadNewsFeed(false)
            ]);
        }
    });

    initCalendarModule();

    initHabitsModule({
        onHabitsChanged: async () => {
            await loadMonthSummary();
        }
    });

    initEntertainmentModule();

    initNewsModule({
        onAdaptationReset: async () => {
            await loadProfile();
        }
    });

    // Реактивная синхронизация при переключении даты в календаре
    store.subscribe('selectedDate', (newDate) => {
        Promise.all([
            loadHabitsForDate(newDate, true),
            loadEntertainmentForDate(newDate)
        ]);
    });

    const { selectedDate, calendarYear, calendarMonth } = store.getState();

    await Promise.all([
        verifyBackendStatus(),
        loadProfile(),
        loadHabitsForDate(selectedDate, true),
        loadMonthSummary(calendarYear, calendarMonth),
        loadEntertainmentForDate(selectedDate),
        loadNewsFeed(false)
    ]);

    refreshIcons();
}

function renderHeaderDate() {
    const subtitle = document.getElementById('header-date-subtitle');
    if (!subtitle) return;

    const formatted = new Date().toLocaleDateString('ru-RU', {
        weekday: 'long',
        day: 'numeric',
        month: 'long'
    });

    subtitle.textContent = `Сегодня: ${formatted}`;
}

async function verifyBackendStatus() {
    const pill = document.getElementById('api-status-pill');
    if (!pill) return;

    try {
        await api.system.health();
        pill.className = 'pill pill--live';
        pill.innerHTML = `<span class="status-dot"></span><span class="btn-label-hide-xs">SQLite Sync</span>`;
    } catch {
        pill.className = 'pill pill--error';
        pill.innerHTML = `<span class="status-dot"></span><span class="btn-label-hide-xs">Offline</span>`;
    }
}

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', bootstrap);
} else {
    bootstrap();
}
```

---

### Шаг 6.4. Подключение ES6-модуля в `wwwroot/index.html`

Открой `wwwroot/index.html` и в самом низу перед закрывающим тегом `</body>` **замени** временный тестовый `<script>...</script>` с Фазы 5 на подключение корневого ES6-модуля:

```html
    <!-- Подключение модульной ES6+ архитектуры (Фаза 6) -->
    <script type="module" src="/js/app.js"></script>
</body>
```

---

### Шаг 6.5. Сценарий комплексного тестирования в браузере (End-to-End + SQLite Persistence)

Сохрани все файлы (**Ctrl + Shift + S**), запусти проект (**F5**) и пройди полный контрольный чек-лист в браузере (открой **DevTools → Network** и **Console**, чтобы убедиться в отсутствии ошибок):

1. **Профиль и Астрология (Persistence Check):**
   - Нажми **«Настроить»** в карточке профиля → введи имя, попробуй выбрать будущую дату рождения (убедись, что датапикер и валидация блокируют её) → введи реальную дату рождения и отметь 2–3 интереса (например, `IT` и `Наука`). Нажми **«Сохранить профиль»**.
   - Проверь: мгновенно обновились KPI возраста (`лет / месяцев / дней`), знак зодиака, блок гороскопа и порядок новостей.
   - Нажми **F5 (перезагрузка страницы в браузере)** — убедись, что все данные профиля подтянулись из `dashboard.db`.

2. **Календарь и Привычки:**
   - Нажми **«Новая привычка»**, выбери иконку и цвет, создай привычку.
   - Отметь выполнение на сегодняшний день — проверь пружинную анимацию чекбокса, рост прогресс-бара, появление зеленой точки в календаре и `🔥 1 дн.`.
   - Кликни в календаре на **вчерашний день** — список привычек переключится на вчерашний день (галочка снята). Отметь привычку на вчерашний день → убедись, что появился стрик **`🔥 2 дн.`** и точка на вчерашней дате в календаре.
   - Нажми **F5** — убедись, что привычки, отметки по разным дням и стрики сохранены.

3. **Мистический блок (Таро 1 раз в день + 3D Кубик):**
   - Нажми **«Вытянуть карту»** — карта перевернется на 180° в 3D и покажет выпавший Аркан.
   - Нажми **F5** — убедись, что карта осталась открытой (`isTarotLocked = true`), повторно вытянуть без сброса нельзя.
   - Нажми **«Сбросить карту»** — карта плавно перевернется рубашкой вверх и позволит вытянуть новую.
   - Нажми **«Бросить кубик»** — 3D-кубик покрутится и остановится точно на выпавшей грани `1..6`. После **F5** выпавшая грань сохраняется.

4. **Умная лента новостей, Explainable AI и Graceful Degradation:**
   - Раскрой кнопку **«Почему это показано мне?»** у первой новости и проверь объяснение весов.
   - Кликни **«Интересно»** на новости из категории, которой нет в интересах (например, `Технологии`) → проверь тост (+0.3), пересортировку ленты и обновление шкалы в модальном окне **«Веса»**.
   - Открой **«Веса» → «Сбросить к дефолтным»** → убедись, что веса вернулись к базовым интересам.
   - *(Опциональная проверка Graceful Degradation)*: в DevTools → вкладка **Network** переключи режим на **Offline** и нажми **«Обновить»** в ленте новостей — убедись, что страница не сломалась, появился красный статус **«Ошибка сети»** и кнопка **«Повторить»**. Верни **No throttling** и нажми **«Повторить»** — лента восстановится.

---

### Чеклист выполненного на ФАЗЕ 6:
- [x] Созданы все 10 ES6+ модулей без фреймворков (`toasts.js`, `theme.js`, `store.js`, `client.js`, `profile.js`, `calendar.js`, `habits.js`, `entertainment.js`, `news.js`, `app.js`).
- [x] Настроен централизованный реактивный Store на `EventTarget` и `AbortController` для отмены гонок запросов.
- [x] Реализованы 3D-анимации Таро и физического кубика D6, интерактивный календарь со стриками, Explainable AI и Graceful Degradation.
- [x] Подключен `<script type="module" src="/js/app.js"></script>` в `wwwroot/index.html`.
