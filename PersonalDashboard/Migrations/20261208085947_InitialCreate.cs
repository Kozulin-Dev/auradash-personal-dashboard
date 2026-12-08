using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PersonalDashboard.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Affirmations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    FocusArea = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Affirmations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Habits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 400, nullable: true),
                    Icon = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Color = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Habits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InterestCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DisplayName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Icon = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    DefaultWeight = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterestCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NewsInteractions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ArticleUrl = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: false),
                    ArticleHash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    ArticleTitle = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    FeedbackType = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    InteractedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NewsInteractions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TarotCards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ArcanaNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Symbol = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Keywords = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    Meaning = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    Advice = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TarotCards", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DisplayName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    BirthDate = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true),
                    AgeYears = table.Column<int>(type: "INTEGER", nullable: true),
                    ZodiacSign = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    InterestsJson = table.Column<string>(type: "TEXT", nullable: false),
                    CategoryWeightsJson = table.Column<string>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HabitLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    HabitId = table.Column<int>(type: "INTEGER", nullable: false),
                    Date = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    IsCompleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HabitLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HabitLogs_Habits_HabitId",
                        column: x => x.HabitId,
                        principalTable: "Habits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DailyEntertainments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Date = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    AffirmationText = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    HoroscopeText = table.Column<string>(type: "TEXT", maxLength: 1500, nullable: true),
                    ZodiacSignSnapshot = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    TarotCardId = table.Column<int>(type: "INTEGER", nullable: true),
                    TarotCardName = table.Column<string>(type: "TEXT", maxLength: 120, nullable: true),
                    TarotCardSymbol = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    TarotCardMeaning = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    TarotCardAdvice = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    TarotDrawnAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsTarotLocked = table.Column<bool>(type: "INTEGER", nullable: false),
                    LastManualResetAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DiceRollValue = table.Column<int>(type: "INTEGER", nullable: true),
                    DiceRolledAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyEntertainments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyEntertainments_TarotCards_TarotCardId",
                        column: x => x.TarotCardId,
                        principalTable: "TarotCards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Affirmations",
                columns: new[] { "Id", "FocusArea", "Text" },
                values: new object[,]
                {
                    { 1, "Фокус", "Я направляю свою энергию на то, что действительно имеет значение сегодня." },
                    { 2, "Рост", "Маленькие ежедневные шаги неизбежно приводят меня к большим результатам." },
                    { 3, "Спокойствие", "Я сохраняю ясность ума и спокойствие в любой ситуации." },
                    { 4, "Уверенность", "У меня достаточно опыта и гибкости, чтобы решить любую задачу дня." },
                    { 5, "Дисциплина", "Мои привычки работают на мое будущее, даже когда мотивация колеблется." },
                    { 6, "Творчество", "Я открыт новым идеям и нахожу нестандартные решения легко и с интересом." },
                    { 7, "Баланс", "Я ценю свое время: работаю с полной отдачей и отдыхаю без чувства вины." },
                    { 8, "Обучение", "Каждая сложная задача — это тренажер для моего мастерства." },
                    { 9, "Решительность", "Сделанное сегодня лучше, чем идеальное завтра — я действую смело." },
                    { 10, "Осознанность", "Я управляю своим вниманием и не отдаю его информационному шуму." },
                    { 11, "Энергия", "Я забочусь о своем теле и разуме, наполняя день качественной энергией." },
                    { 12, "Стойкость", "Трудности — это временный контекст, а не преграда для моего движения вперед." },
                    { 13, "Прогресс", "Я сравниваю себя только с собой вчерашним и отмечаю свой реальный рост." },
                    { 14, "Гармония", "Я выбираю конструктивный диалог и доброжелательность к себе и окружающим." },
                    { 15, "Ясность", "Мои приоритеты выстроены четко, и я спокойно двигаюсь шаг за шагом." },
                    { 16, "Адаптивность", "Изменения приносят новые возможности, и я умею их замечать." },
                    { 17, "Мастерство", "Я довожу важные дела до завершенности с вниманием к деталям." },
                    { 18, "Благодарность", "Я замечаю хорошие события каждого дня и опираюсь на них." },
                    { 19, "Лидерство", "Я беру ответственность за свои решения и создаю порядок вокруг себя." },
                    { 20, "Оптимизм", "Сегодняшний день несет ценный опыт, полезные встречи и поводы для улыбки." }
                });

            migrationBuilder.InsertData(
                table: "InterestCategories",
                columns: new[] { "Id", "Code", "DefaultWeight", "DisplayName", "Icon" },
                values: new object[,]
                {
                    { 1, "IT", 1.0, "IT и разработка", "💻" },
                    { 2, "Tech", 1.0, "Технологии и гаджеты", "🚀" },
                    { 3, "Science", 1.0, "Наука и космос", "🔬" },
                    { 4, "World", 1.0, "Мир и события", "🌍" },
                    { 5, "Business", 1.0, "Бизнес и финансы", "📈" },
                    { 6, "Design", 1.0, "Дизайн и UX", "🎨" }
                });

            migrationBuilder.InsertData(
                table: "TarotCards",
                columns: new[] { "Id", "Advice", "ArcanaNumber", "Keywords", "Meaning", "Name", "Symbol" },
                values: new object[,]
                {
                    { 1, "Позвольте себе любопытство новичка и не бойтесь экспериментировать.", 0, "Новое начало, свобода, спонтанность", "День открывает чистую страницу. Отличный момент сделать шаг в неизведанное без лишних страхов.", "Шут", "🌬️" },
                    { 2, "Переходите от планирования к активным действиям прямо сейчас.", 1, "Воля, мастерство, инициатива", "У вас уже есть все необходимые ресурсы и навыки для реализации задуманного.", "Маг", "🪄" },
                    { 3, "Не торопите события — наблюдайте и собирайте контекст.", 2, "Интуиция, знание, тишина", "Ответы скрыты глубже поверхностных фактов. Стоит прислушаться к внутреннему чутью.", "Верховная Жрица", "🌙" },
                    { 4, "Вложите внимание в то, что приносит вам радость и долгосрочные плоды.", 3, "Созидание, изобилие, комфорт", "Благоприятный период для творчества, заботы о себе и развития проектов.", "Императрица", "🌿" },
                    { 5, "Разбейте большую задачу на конкретные шаги и придерживайтесь плана.", 4, "Структура, порядок, дисциплина", "Системный подход и четкие границы принесут сегодня лучший результат.", "Император", "🏛️" },
                    { 6, "Изучите первоисточники и не пренебрегайте фундаментальными правилами.", 5, "Опыт, обучение, принципы", "Время обратиться к проверенным методам, менторству или глубокому обучению.", "Иерофант", "📜" },
                    { 7, "Выбирайте то, что откликается искренне, а не из чувства долга.", 6, "Выбор, гармония, ценности", "Предстоит важный выбор, в котором нужно согласовать разум и личные ценности.", "Влюбленные", "💞" },
                    { 8, "Держите вожжи крепко: сфокусируйтесь на одной главной цели.", 7, "Прорыв, фокус, движение", "Мощный импульс для преодоления препятствий и ускорения прогресса.", "Колесница", "⚡" },
                    { 9, "Действуйте терпеливо и мягко, но сохраняйте твердость намерений.", 8, "Стойкость, мягкая уверенность, самообладание", "Внутреннее спокойствие сегодня сильнее любого внешнего давления.", "Сила", "🦁" },
                    { 10, "Выделите время на глубокую концентрацию без отвлечений.", 9, "Рефлексия, фокус, уединение", "Полезно снизить информационный шум и навести порядок в собственных мыслях.", "Отшельник", "🏮" },
                    { 11, "Сохраняйте гибкость и быстро адаптируйтесь к новым вводным.", 10, "Поворот, шанс, цикличность", "Обстоятельства меняются — будьте готовы поймать удачное стечение событий.", "Колесо Фортуны", "🎡" },
                    { 12, "Уберите лишние эмоции и посмотрите на ситуацию со стороны.", 11, "Баланс, объективность, решение", "День требует честной оценки фактов и взвешенных, прозрачных решений.", "Справедливость", "⚖️" },
                    { 13, "Иногда осознанная пауза экономит недели лишней суеты.", 12, "Новый взгляд, пауза, переосмысление", "Если привычный путь забуксовал, попробуйте взглянуть на задачу под другим углом.", "Повешенный", "🔄" },
                    { 14, "Отпустите то, что больше не работает, и смело переходите к следующему этапу.", 13, "Обновление, завершение этапа, рост", "Старые привычки или подходы отжили свое, освобождая место для нового.", "Смерть (Трансформация)", "🦋" },
                    { 15, "Соблюдайте баланс и избегайте крайностей.", 14, "Гармония, ритм, синтез", "Устойчивый темп важнее рывков. Ищите золотую середину между работой и отдыхом.", "Умеренность", "🌊" },
                    { 16, "Осознайте свои триггеры и верните себе контроль над приоритетами.", 15, "Амбиции, привязанности, проверка границ", "Обратите внимание на то, что забирает ваше внимание или вызывает зависимость.", "Дьявол (Искушение)", "🔗" },
                    { 17, "Не держитесь за хрупкие конструкции — стройте на надежном фундаменте.", 16, "Озарение, разрушение иллюзий, ясность", "Внезапное понимание сути поможет избавиться от ложных ожиданий.", "Башня", "🌩️" },
                    { 18, "Держите перед глазами долгосрочную цель и доверяйте процессу.", 17, "Вдохновение, надежда, ориентир", "Светлый период ясности и веры в выбранное направление.", "Звезда", "⭐" },
                    { 19, "Отложите судьбоносные решения до прояснения деталей.", 18, "Подсознание, туман, воображение", "Не все сегодня выглядит таким, каким является на самом деле. Проверяйте факты.", "Луна", "🌒" },
                    { 20, "Делитесь идеями открыто — ваша энергия притягивает союзников.", 19, "Энергия, успех, ясность", "Прекрасный день для видимых результатов, общения и искренней радости.", "Солнце", "☀️" },
                    { 21, "Сделайте выводы из прошлого опыта и смело двигайтесь дальше.", 20, "Призвание, итоги, обновление", "Время оценить пройденный путь и ответить на важный внутренний вызов.", "Суд (Пробуждение)", "🎺" },
                    { 22, "Отпразднуйте свои достижения перед тем, как ставить следующую цель.", 21, "Завершенность, триумф, целостность", "Цикл успешно завершается, принося чувство удовлетворения и готовность к новым горизонтам.", "Мир", "🌐" }
                });

            migrationBuilder.InsertData(
                table: "UserProfiles",
                columns: new[] { "Id", "AgeYears", "BirthDate", "CategoryWeightsJson", "DisplayName", "InterestsJson", "UpdatedAtUtc", "ZodiacSign" },
                values: new object[] { 1, null, null, "{}", "Пользователь", "[]", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

            migrationBuilder.CreateIndex(
                name: "IX_DailyEntertainments_Date",
                table: "DailyEntertainments",
                column: "Date",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DailyEntertainments_TarotCardId",
                table: "DailyEntertainments",
                column: "TarotCardId");

            migrationBuilder.CreateIndex(
                name: "IX_HabitLogs_Date",
                table: "HabitLogs",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_HabitLogs_HabitId_Date",
                table: "HabitLogs",
                columns: new[] { "HabitId", "Date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Habits_IsActive",
                table: "Habits",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_InterestCategories_Code",
                table: "InterestCategories",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NewsInteractions_ArticleHash",
                table: "NewsInteractions",
                column: "ArticleHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NewsInteractions_Category_FeedbackType",
                table: "NewsInteractions",
                columns: new[] { "Category", "FeedbackType" });

            migrationBuilder.CreateIndex(
                name: "IX_NewsInteractions_InteractedAtUtc",
                table: "NewsInteractions",
                column: "InteractedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_TarotCards_ArcanaNumber",
                table: "TarotCards",
                column: "ArcanaNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Affirmations");

            migrationBuilder.DropTable(
                name: "DailyEntertainments");

            migrationBuilder.DropTable(
                name: "HabitLogs");

            migrationBuilder.DropTable(
                name: "InterestCategories");

            migrationBuilder.DropTable(
                name: "NewsInteractions");

            migrationBuilder.DropTable(
                name: "UserProfiles");

            migrationBuilder.DropTable(
                name: "TarotCards");

            migrationBuilder.DropTable(
                name: "Habits");
        }
    }
}
