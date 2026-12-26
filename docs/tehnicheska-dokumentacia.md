# Техническа документация

## Архитектура

Приложението е ASP.NET Core **MVC** (модел – изглед – контролер):

1. Браузърът изпраща заявка, а маршрутът `{controller=Home}/{action=Index}/{id?}` избира контролер и действие.
2. **Контролерът** проверява правата и данните, чете или записва в базата чрез `ApplicationDbContext` и избира изглед.
3. **ViewModel** носи само нужните за страницата данни. Така формата не може да промени поле, което не показва.
4. **Изгледът** (Razor) създава HTML.

```mermaid
flowchart LR
    B[Браузър] -->|заявка| C[Контролер]
    C --> S[BonusService]
    S --> K[BonusCalculator]
    C --> D[(SQL Server)]
    S --> D
    C -->|ViewModel| V[Razor изглед]
    V -->|HTML| B
```

## Структура на проекта

| Папка | Съдържание |
|---|---|
| `Areas/Identity` | Вход, регистрация, изход |
| `Common/BaseModels` | `BaseTableViewModel<T>`: странициране на всички списъци |
| `Common/Constants` | Имената на ролите |
| `Common/Enums` | Отдели и статуси на бонуса |
| `Common/Extensions` | Показване на суми, проценти и имена на enum стойности |
| `Common/Utils` | Списъците за падащите менюта |
| `Common/Validation` | Съобщения, шаблони за имейл и телефон, проверка за бъдеща дата |
| `Controllers` | По един контролер за всяка част от сайта |
| `Data` | Връзка с базата, модели (`Entities`) и начални данни (`Seed`) |
| `Services` | `BonusCalculator` (формулата) и `BonusService` (точки, преизчисляване, заключване) |
| `ViewModels`, `Views` | Данни и изгледи на страниците |
| `wwwroot` | Стилове, скриптове, шрифтове и изображения |
| `BonusPlus.Tests` | Unit тестове |

## База данни

```mermaid
erDiagram
    AspNetUsers ||--o{ WorkEvents : "служител"
    AspNetUsers ||--o{ WorkEvents : "въведено от"
    AspNetUsers ||--o{ AnnualBonuses : "получава"
    EventTypes ||--o{ WorkEvents : "вид"
    AspNetUsers ||--o{ AspNetUserRoles : "има"
    AspNetRoles ||--o{ AspNetUserRoles : "роля"

    AspNetUsers {
        nvarchar Id PK
        nvarchar Email
        nvarchar PasswordHash
        nvarchar PhoneNumber
        nvarchar FirstName
        nvarchar LastName
        int Department
        bit IsActive
    }
    AspNetRoles {
        nvarchar Id PK
        nvarchar Name
    }
    AspNetUserRoles {
        nvarchar UserId PK, FK
        nvarchar RoleId PK, FK
    }
    EventTypes {
        int Id PK
        nvarchar Name UK
        int Points
        bit IsActive
    }
    WorkEvents {
        int Id PK
        nvarchar EmployeeId FK
        int EventTypeId FK
        date Date
        int Quantity
        nvarchar Comment
        nvarchar CreatedById FK
        int TotalPoints
    }
    AnnualBonuses {
        int Id PK
        nvarchar EmployeeId FK "уникален заедно с Year"
        int Year
        decimal Target
        decimal Result
        decimal BaseAmount
        decimal CompletionPercent
        int BehaviorPoints
        decimal BonusAmount
        int Status
    }
```

Показани са таблиците, с които приложението работи. ASP.NET Core Identity създава и няколко помощни (`AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens`, `AspNetRoleClaims`).

- Базата се създава от миграциите в `Migrations` (подход Code First) или със скрипта `database/create-database.sql`.
- Външните ключове са `Restrict`: запис с история не може да бъде изтрит. `WorkEvents` сочи два пъти към потребител, а SQL Server не позволява два пътя за каскадно изтриване.
- Уникалният индекс (`EmployeeId`, `Year`) гарантира най-много един бонус за година дори при две едновременни заявки.
- `Department` и `Status` са `enum` в кода и цяло число в базата.
- `TotalPoints` се пази при записа, за да не се променят старите събития, когато се сменят точките на вида.

## Изчисляване на бонуса

Формулата е само на едно място: `Services/BonusCalculator.cs`. Ползват я записът на бонус, преизчисляването и калкулаторът на началната страница.

1. Изпълнение = резултат × 100 / цел.
2. Изпълнение под 70% → бонус 0.
3. Изпълнение над 120% → брои се за 120%.
4. Бонус = базова сума × изпълнение / 100 + точки × 10 лв.
5. Отрицателен бонус → 0. Закръгляване до стотинка.

Сумите са от тип `decimal`, защото `double` не пази точно десетичните дроби.

**Преизчисляване.** След всяко добавяне, промяна или изтриване на събитие `WorkEventController` извиква `BonusService.RecalculateYear`. Ако бонусът още не е одобрен, точките и сумата му се обновяват.

**Заключване.** `BonusService.IsYearLocked` връща `true`, когато бонусът за годината е одобрен или изплатен. Тогава нито той, нито събитията могат да се променят.

```mermaid
stateDiagram-v2
    [*] --> Изчислен
    Изчислен --> Одобрен
    Изчислен --> Отхвърлен
    Отхвърлен --> Изчислен : редактиране
    Одобрен --> Изплатен
    Изплатен --> [*]
```

## Контролери

| Контролер | Достъп | Действия |
|---|---|---|
| `HomeController` | всички | Начална страница или табло, калкулатор (JSON), помощ, грешки |
| `UserController` | администратор | Списък с търсене, добавяне, редактиране, активиране, изтриване |
| `EventTypeController` | администратор | Видове събития |
| `WorkEventController` | влезли; промени: администратор и мениджър | Събития с филтри, сортиране и страниране |
| `AnnualBonusController` | влезли; промени: администратор | Бонуси, детайли, смяна на статус |
| `ReportController` | администратор | Бонуси по отдели и класация |
| `ProfileController` | влезли | Лични данни и парола |

## Сигурност

- **Пароли:** ASP.NET Core Identity пази само хеш. След 5 грешни опита входът се заключва за 5 минути.
- **Права:** `[Authorize(Roles = ...)]` пази цели страници. Методите `GetVisibleEvents` и `GetVisibleBonuses` ограничават и кои записи се виждат, затова чужд запис не се отваря и с ръчно написан адрес.
- **Подправени заявки:** стойностите от падащите менюта се проверяват отново на сървъра. Мениджърът не може да запише събитие за чужд отдел или за себе си.
- **CSRF:** всяка POST заявка се проверява за anti-forgery токен.
- **SQL инжекция:** заявките минават през Entity Framework, който ги параметризира.
- **XSS:** Razor кодира всеки показан текст.
- **Деактивиране:** профилът се проверява при всяка заявка, затова деактивиран потребител губи достъп веднага.

## Валидация

Правилата са атрибути във ViewModel класовете (`[Required]`, `[Range]`, `[RegularExpression]`, `[NotInFuture]`). Браузърът ги проверява с jQuery Validation, а сървърът – отново с `ModelState.IsValid`, защото проверката в браузъра може да се заобиколи.

## Дизайн

Темата е пчелен кошер: менюто е пита, бонусът е буркан с мед, статусът е етикет. Цветовете и шрифтовете са променливи в `wwwroot/css/tokens.css`, общите стилове са в `site.css`, бурканите в `jar.css`, а началната страница в `landing.css`. Сайтът работи на телефон, с клавиатура и без анимации, ако потребителят ги е изключил в системата си.

### Изображения

Всички илюстрации са генерирани с Gemini за този проект. Фонът на героите и предметите е изрязан, а файловете са записани като WebP в `wwwroot/img`.

| Файл | Къде се вижда |
|---|---|
| `sky`, `cloud`, `hills-far`, `hills-near`, `meadow-hives` | Слоевете на поляната в началната страница; част от тях са и фон на входа и регистрацията |
| `skep-hive` | Кошерът, в който се влиза при скролиране, и страниците за вход и регистрация |
| `hive-interior` | Вътрешността на кошера в началната страница |
| `honey-extractor`, `honey-extractor-spin` | Центрофугата с примерния бонус; вторият файл е анимацията, която се заменя с неподвижната картинка при изключени анимации |
| `smoker` | Секцията с видовете събития, „Нямате достъп“ и страниците за грешка |
| `queen-bee`, `bee-manager`, `bee-worker` | Трите роли: началната страница, таблото, помощта и малкият портрет горе (`…-face`) |
| `bee-sleeping` | Празни списъци, грешен адрес и краят на началната страница |
| `night-meadow` | Краят на началната страница и страниците за грешка |

Бурканите, килийките, стичащият се мед, преходите между секциите (`edge-…`), границата на менюто (`rail…`, `planks`) и иконите са рисувани като SVG и CSS, защото се променят спрямо данните или размера на екрана.
