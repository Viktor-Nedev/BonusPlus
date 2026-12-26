# БонусПлюс

Уеб приложение, което изчислява годишните бонуси на служителите по ясни правила. Мениджърите записват събития (похвали, извънреден труд, закъснения), администраторът въвежда годишните резултати, а всеки служител вижда стъпка по стъпка как е получен неговият бонус.

Дипломен проект по професия „Приложен програмист“, специалност „Приложно програмиране“.

![Начална страница](docs/images/nachalo.jpg)

| Детайли на бонус | Справки |
|---|---|
| ![Бонусът със сметката стъпка по стъпка](docs/images/bonus-detaili.jpg) | ![Бонуси по отдели и класация](docs/images/spravki.jpg) |

Центрофугата в началната страница показва как работи формулата, преди човек да е влязъл в системата:

![Центрофугата с примерен бонус](docs/images/centrofuga.jpg)

## Какво може

| | Администратор | Мениджър | Служител |
|---|---|---|---|
| Потребители и видове събития | добавя, редактира, изтрива | – | – |
| Събития | всички | вижда отдела си, променя само въведените от него | вижда своите |
| Годишни бонуси | създава, одобрява, отхвърля, изплаща | вижда отдела си | вижда своите |
| Справки | да | – | – |
| Личен профил | да | да | да |

**Формулата:** бонус = базова сума × изпълнение / 100 + точки за поведение × 10 лв. Под 70% изпълнение няма бонус, а над 120% се брои за 120%. Отрицателен бонус става 0.

## Технологии

- ASP.NET Core MVC (.NET 8), C#
- Entity Framework Core 8, SQL Server LocalDB
- ASP.NET Core Identity (вход, роли, хеширане на паролите)
- Bootstrap 5, jQuery Validation
- GSAP и Lenis за движението на началната страница
- xUnit за unit тестовете

## Инсталиране и стартиране

**Нужно е:**

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB (идва с Visual Studio 2022 или със SQL Server Express)

**Стъпки:**

```powershell
git clone https://github.com/Viktor-Nedev/BonusPlus.git
cd BonusPlus
dotnet run --project BonusPlus --launch-profile http
```

После отворете <http://localhost:5076>. Във Visual Studio: отворете `BonusPlus.sln` и натиснете F5.

При първото стартиране приложението само създава базата `BonusPlus`, таблиците, ролите и примерните данни. Базата може да се създаде и ръчно с [database/create-database.sql](database/create-database.sql).

### Друга база данни

Връзката е в `BonusPlus/appsettings.json`, ключ `ConnectionStrings:DefaultConnection`. За друг SQL Server сменете частта `Server=...`.

### Тестови акаунти

По един за всяка роля. Паролата за всички е `Kosher2026`.

| Роля | Имейл | Какво да пробвате |
|---|---|---|
| Администратор | admin@bonusplus.local | потребители, видове събития, бонуси, справки |
| Мениджър | manager@bonusplus.local | събитията на отдел „Продажби“ |
| Служител | employee@bonusplus.local | бонус с примера от заданието (1020 лв.) |

Създават се само в режим Development. Ако някой от трите липсва, се създава отново при следващото стартиране.

### Други примерни профили

Със същата парола, за да има данни в списъците и справките:

| Роля | Имейл |
|---|---|
| Мениджър „Продажби“ | prodajbi@bonusplus.local |
| Мениджър „Поддръжка“ | poddrajka@bonusplus.local |
| Мениджър „Склад“ | sklad@bonusplus.local |
| Служител „Продажби“ | maya@bonusplus.local |
| Служител „Поддръжка“ | elena@bonusplus.local |
| Неактивен служител | nova@bonusplus.local |

За да върнете примерните данни в началния им вид, изтрийте базата и стартирайте отново:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "DROP DATABASE BonusPlus"
```

### Истинско внедряване

В режим Production няма примерни данни. Първият администратор се задава с две променливи на средата преди първото стартиране:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Production"
$env:FirstAdmin__Email = "admin@firma.bg"
$env:FirstAdmin__Password = "ваша силна парола"
dotnet run --project BonusPlus -c Release --no-launch-profile
```

След първия вход махнете паролата от средата. Останалите се регистрират сами и чакат да бъдат активирани.

## Тестове

```powershell
dotnet test
```

Unit тестовете проверяват формулата, включително примера от заданието (1020 лв.). Сценариите и резултатите от тях са в [docs/testove.md](docs/testove.md).

## Документация

- [Ръководство за потребителя](docs/rukovodstvo.md)
- [Техническа документация](docs/tehnicheska-dokumentacia.md)
- [Тестови сценарии](docs/testove.md)
- Помощ в самото приложение: `/Home/Help`

## Използвани източници

- Документация на [ASP.NET Core](https://learn.microsoft.com/aspnet/core/) и [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- [Bootstrap](https://getbootstrap.com/), [jQuery](https://jquery.com/) и [jQuery Validation](https://jqueryvalidation.org/): лиценз MIT
- [GSAP](https://gsap.com/): безплатен стандартен лиценз; [Lenis](https://github.com/darkroomengineering/lenis): лиценз MIT
- Шрифтове Dela Gothic One, Sofia Sans и Sofia Sans Condensed от [Google Fonts](https://fonts.google.com/): лиценз SIL Open Font License
- Илюстрации (герои, поляни, кошери, центрофуга, пушилка): генерирани с [Gemini](https://gemini.google.com/) специално за този проект; пълният списък е в [техническата документация](docs/tehnicheska-dokumentacia.md#изображения)
- Бурканите, килийките и иконите са рисувани като SVG за проекта
