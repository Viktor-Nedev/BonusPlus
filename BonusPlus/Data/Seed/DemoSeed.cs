using BonusPlus.Common.Constants;
using BonusPlus.Common.Enums;
using BonusPlus.Data.Entities;
using BonusPlus.Services;
using Microsoft.AspNetCore.Identity;

namespace BonusPlus.Data.Seed
{
    // Примерни данни за демонстрация. Всички имена, имейли и телефони са измислени.
    public static class DemoSeed
    {
        public const string DemoPassword = "Kosher2026";

        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            if (!context.Users.Any())
                await AddDemoData(context, userManager);

            await AddTestAccounts(context, userManager);
        }

        // По един лесен за запомняне акаунт за всяка роля. Проверява се при всяко стартиране
        // и ако някой липсва, се създава отново. Останалите данни не се променят.
        private static async Task AddTestAccounts(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            if (await userManager.FindByEmailAsync(GetEmail("admin")) == null)
                await CreateUser(userManager, "admin", "Калина", "Медарова", Department.Administration, RoleNames.Administrator);

            ApplicationUser? manager = await userManager.FindByEmailAsync(GetEmail("manager"));
            if (manager == null)
                manager = await CreateUser(userManager, "manager", "Мартин", "Тестов", Department.Sales, RoleNames.Manager);

            if (await userManager.FindByEmailAsync(GetEmail("employee")) == null)
            {
                var employee = await CreateUser(userManager, "employee", "Мила", "Тестова", Department.Sales, RoleNames.Employee);
                AddExampleBonus(context, manager, employee);
            }
        }

        // Примерът от заданието: 90% изпълнение, 12 точки и база 1000 лв. дават бонус 1020 лв.
        private static void AddExampleBonus(ApplicationDbContext context, ApplicationUser manager, ApplicationUser employee)
        {
            int lastYear = DateTime.Today.Year - 1;

            AddExampleEvent(context, manager, employee, "Похвала от клиент", 1, new DateTime(lastYear, 3, 14));
            AddExampleEvent(context, manager, employee, "Извънреден труд (за час)", 2, new DateTime(lastYear, 6, 20));
            AddExampleEvent(context, manager, employee, "Помощ на колега", 1, new DateTime(lastYear, 10, 8));
            context.SaveChanges();

            AddBonus(context, new BonusService(context), employee, lastYear, 180000, BonusStatus.Calculated);
            context.SaveChanges();
        }

        private static void AddExampleEvent(ApplicationDbContext context, ApplicationUser manager, ApplicationUser employee,
            string eventTypeName, int quantity, DateTime date)
        {
            // Администраторът може да е преименувал или изтрил вида събитие.
            EventType? eventType = context.EventTypes.FirstOrDefault(t => t.Name == eventTypeName);
            if (eventType == null)
                return;

            context.WorkEvents.Add(new WorkEvent
            {
                EmployeeId = employee.Id,
                EventTypeId = eventType.Id,
                CreatedById = manager.Id,
                Date = date,
                Quantity = quantity,
                TotalPoints = eventType.Points * quantity,
            });
        }

        private static async Task AddDemoData(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            var salesManager = await CreateUser(userManager, "prodajbi", "Борис", "Липов", Department.Sales, RoleNames.Manager);
            var supportManager = await CreateUser(userManager, "poddrajka", "Ралица", "Акациева", Department.Support, RoleNames.Manager);
            var warehouseManager = await CreateUser(userManager, "sklad", "Стоян", "Кошеров", Department.Warehouse, RoleNames.Manager);

            // Служителите на всеки мениджър.
            var teams = new Dictionary<ApplicationUser, List<ApplicationUser>>
            {
                [salesManager] = new List<ApplicationUser>
                {
                    await CreateUser(userManager, "maya", "Мая", "Слънчева", Department.Sales, RoleNames.Employee),
                    await CreateUser(userManager, "ivo", "Иво", "Полянов", Department.Sales, RoleNames.Employee),
                    await CreateUser(userManager, "desi", "Десислава", "Цветкова", Department.Sales, RoleNames.Employee),
                },
                [supportManager] = new List<ApplicationUser>
                {
                    await CreateUser(userManager, "petar", "Петър", "Росенов", Department.Support, RoleNames.Employee),
                    await CreateUser(userManager, "elena", "Елена", "Маковска", Department.Support, RoleNames.Employee),
                    await CreateUser(userManager, "niki", "Николай", "Ливадов", Department.Support, RoleNames.Employee),
                },
                [warehouseManager] = new List<ApplicationUser>
                {
                    await CreateUser(userManager, "georgi", "Георги", "Дъбов", Department.Warehouse, RoleNames.Employee),
                    await CreateUser(userManager, "vanya", "Ваня", "Пчеларова", Department.Warehouse, RoleNames.Employee),
                    await CreateUser(userManager, "kiril", "Кирил", "Восъков", Department.Warehouse, RoleNames.Employee),
                },
            };

            // Новорегистриран служител, който чака администраторът да го активира.
            await CreateUser(userManager, "nova", "Теодора", "Зорницова", Department.Sales, RoleNames.Employee, isActive: false);

            var eventTypes = new List<EventType>
            {
                new EventType { Name = "Похвала от клиент", Points = 5, IsActive = true },
                new EventType { Name = "Извънреден труд (за час)", Points = 2, IsActive = true },
                new EventType { Name = "Помощ на колега", Points = 3, IsActive = true },
                new EventType { Name = "Предложение за подобрение", Points = 8, IsActive = true },
                new EventType { Name = "Лош коментар от клиент", Points = -10, IsActive = true },
                new EventType { Name = "Закъснение", Points = -3, IsActive = true },
                new EventType { Name = "Участие в изложение", Points = 6, IsActive = false },
            };
            context.EventTypes.AddRange(eventTypes);
            context.SaveChanges();

            AddEvents(context, teams, eventTypes.Where(t => t.IsActive).ToList());
            context.SaveChanges();

            AddBonuses(context, new BonusService(context), teams.Values.SelectMany(employees => employees).ToList());
            context.SaveChanges();
        }

        private static string GetEmail(string emailName)
        {
            return $"{emailName}@bonusplus.local";
        }

        private static async Task<ApplicationUser> CreateUser(UserManager<ApplicationUser> userManager, string emailName,
            string firstName, string lastName, Department department, string role, bool isActive = true)
        {
            string email = GetEmail(emailName);
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                PhoneNumber = "0880000000",
                FirstName = firstName,
                LastName = lastName,
                Department = department,
                IsActive = isActive,
            };

            IdentityResult result = await userManager.CreateAsync(user, DemoPassword);
            if (!result.Succeeded)
                throw new InvalidOperationException($"Примерният потребител {email} не беше създаден.");

            await userManager.AddToRoleAsync(user, role);
            return user;
        }

        // Събития за миналата и текущата година, винаги с дата до днес.
        private static void AddEvents(ApplicationDbContext context,
            Dictionary<ApplicationUser, List<ApplicationUser>> teams, List<EventType> eventTypes)
        {
            // Фиксирано начално число, за да са едни и същи данните при всяко създаване.
            var random = new Random(12);
            DateTime firstDay = new DateTime(DateTime.Today.Year - 1, 1, 1);
            int daysUntilToday = (DateTime.Today - firstDay).Days;

            foreach (var (manager, employees) in teams)
            {
                foreach (ApplicationUser employee in employees)
                {
                    for (int i = 0; i < 12; i++)
                    {
                        EventType eventType = eventTypes[random.Next(eventTypes.Count)];
                        int quantity = eventType.Name.StartsWith("Извънреден") ? random.Next(1, 6) : 1;

                        context.WorkEvents.Add(new WorkEvent
                        {
                            EmployeeId = employee.Id,
                            EventTypeId = eventType.Id,
                            CreatedById = manager.Id,
                            Date = firstDay.AddDays(random.Next(daysUntilToday + 1)),
                            Quantity = quantity,
                            TotalPoints = eventType.Points * quantity,
                        });
                    }
                }
            }
        }

        // Бонуси за последните две години, така че да има пример за всеки статус.
        private static void AddBonuses(ApplicationDbContext context, BonusService bonusService, List<ApplicationUser> employees)
        {
            int thisYear = DateTime.Today.Year;
            decimal[] results = { 180000, 236000, 131000, 205000, 158000, 260000, 199000, 171000, 149000 };
            BonusStatus[] statuses =
            {
                BonusStatus.Paid, BonusStatus.Paid, BonusStatus.Rejected,
                BonusStatus.Paid, BonusStatus.Approved, BonusStatus.Paid,
                BonusStatus.Approved, BonusStatus.Paid, BonusStatus.Calculated,
            };

            for (int i = 0; i < employees.Count; i++)
            {
                AddBonus(context, bonusService, employees[i], thisYear - 1, results[i], statuses[i]);

                // За текущата година са въведени само част от бонусите.
                if (i % 2 == 0)
                    AddBonus(context, bonusService, employees[i], thisYear, results[i] + 14000, BonusStatus.Calculated);
            }
        }

        private static void AddBonus(ApplicationDbContext context, BonusService bonusService,
            ApplicationUser employee, int year, decimal result, BonusStatus status)
        {
            var bonus = new AnnualBonus
            {
                EmployeeId = employee.Id,
                Year = year,
                Target = 200000,
                Result = result,
                BaseAmount = 1000,
                Status = status,
            };
            bonusService.Calculate(bonus);
            context.AnnualBonuses.Add(bonus);
        }
    }
}
