using BonusPlus.Common.Constants;
using BonusPlus.Common.Enums;
using BonusPlus.Common.Utils;
using BonusPlus.Data;
using BonusPlus.Data.Entities;
using BonusPlus.Services;
using BonusPlus.ViewModels.WorkEvent;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BonusPlus.Controllers
{
    [Authorize]
    public class WorkEventController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BonusService _bonusService;
        private readonly UserManager<ApplicationUser> _userManager;

        public WorkEventController(ApplicationDbContext context, BonusService bonusService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _bonusService = bonusService;
            _userManager = userManager;
        }

        public IActionResult Index(WorkEventTableViewModel model)
        {
            IQueryable<WorkEvent> query = GetVisibleEvents();
            query = Search(model, query);
            query = OrderBy(model, query);

            model.LoadPage(query
                .Include(e => e.Employee)
                .Include(e => e.EventType)
                .Include(e => e.CreatedBy));

            foreach (WorkEvent workEvent in model.Data)
            {
                if (_bonusService.IsYearLocked(workEvent.EmployeeId, workEvent.Date.Year))
                    model.LockedIds.Add(workEvent.Id);
                else if (CanEdit(workEvent))
                    model.EditableIds.Add(workEvent.Id);
            }

            if (!User.IsInRole(RoleNames.Employee))
                model.Employees = DropdownHelper.GetEmployeeList(_context, GetManagerDepartment());
            model.EventTypes = DropdownHelper.GetEventTypeList(_context);
            return View(model);
        }

        [Authorize(Roles = RoleNames.AdministratorOrManager)]
        public IActionResult Create()
        {
            var viewModel = new WorkEventViewModel();
            LoadDropdowns(viewModel, null);
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.AdministratorOrManager)]
        public IActionResult Create(WorkEventViewModel viewModel)
        {
            LoadDropdowns(viewModel, null);
            ValidateChoices(viewModel);
            if (!ModelState.IsValid)
                return View(viewModel);

            var entity = new WorkEvent { CreatedById = _userManager.GetUserId(User)! };
            try
            {
                Save(entity, viewModel);
            }
            catch (DbUpdateException)
            {
                TempData["error"] = "Събитието не може да бъде добавено!";
                return View(viewModel);
            }

            TempData["success"] = "Събитието е добавено успешно!";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = RoleNames.AdministratorOrManager)]
        public IActionResult Update(int id)
        {
            WorkEvent? entity = FindEditable(id);
            if (entity == null)
                return RedirectToAction("Index");

            var viewModel = new WorkEventViewModel();
            viewModel.MapFrom(entity);
            LoadDropdowns(viewModel, entity);
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.AdministratorOrManager)]
        public IActionResult Update(WorkEventViewModel viewModel)
        {
            WorkEvent? entity = FindEditable(viewModel.Id ?? 0);
            if (entity == null)
                return RedirectToAction("Index");

            LoadDropdowns(viewModel, entity);
            ValidateChoices(viewModel);
            if (!ModelState.IsValid)
                return View(viewModel);

            try
            {
                Save(entity, viewModel);
            }
            catch (DbUpdateException)
            {
                TempData["error"] = "Промените не бяха записани!";
                return View(viewModel);
            }

            TempData["success"] = "Събитието е записано успешно!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.AdministratorOrManager)]
        public IActionResult Delete(int id)
        {
            WorkEvent? entity = FindEditable(id);
            if (entity == null)
                return RedirectToAction("Index");

            try
            {
                _context.WorkEvents.Remove(entity);
                _context.SaveChanges();
                _bonusService.RecalculateYear(entity.EmployeeId, entity.Date.Year);
                TempData["success"] = "Събитието е изтрито успешно!";
            }
            catch (DbUpdateException)
            {
                TempData["error"] = "Възникна грешка при изтриването!";
            }
            return RedirectToAction("Index");
        }

        // Администраторът вижда всичко, мениджърът – своя отдел, служителят – само своите събития.
        private IQueryable<WorkEvent> GetVisibleEvents()
        {
            IQueryable<WorkEvent> query = _context.WorkEvents;

            if (User.IsInRole(RoleNames.Administrator))
                return query;

            if (User.IsInRole(RoleNames.Manager))
            {
                Department? department = GetManagerDepartment();
                return query.Where(e => e.Employee.Department == department);
            }

            string userId = _userManager.GetUserId(User)!;
            return query.Where(e => e.EmployeeId == userId);
        }

        // Отделът на влезлия мениджър; null за администратора, защото той няма ограничение.
        private Department? GetManagerDepartment()
        {
            if (!User.IsInRole(RoleNames.Manager))
                return null;

            return _context.Users.Find(_userManager.GetUserId(User))!.Department;
        }

        // Мениджърът променя само събитията, които самият той е въвел.
        private bool CanEdit(WorkEvent workEvent)
        {
            return User.IsInRole(RoleNames.Administrator)
                || (User.IsInRole(RoleNames.Manager) && workEvent.CreatedById == _userManager.GetUserId(User));
        }

        // Намира събитие и проверява дали може да се променя. При проблем оставя съобщение и връща null.
        private WorkEvent? FindEditable(int id)
        {
            WorkEvent? entity = GetVisibleEvents().FirstOrDefault(e => e.Id == id);

            if (entity == null)
                TempData["error"] = "Събитието не може да бъде намерено!";
            else if (!CanEdit(entity))
                TempData["error"] = "Можете да променяте само събитията, които сте въвели вие!";
            else if (_bonusService.IsYearLocked(entity.EmployeeId, entity.Date.Year))
                TempData["error"] = $"Бонусът за {entity.Date.Year} г. вече е одобрен и събитието е заключено!";
            else
                return entity;

            return null;
        }

        private void LoadDropdowns(WorkEventViewModel viewModel, WorkEvent? entity)
        {
            viewModel.Employees = DropdownHelper.GetEmployeeList(_context, GetManagerDepartment(), entity?.EmployeeId);
            viewModel.EventTypes = DropdownHelper.GetEventTypeList(_context, entity?.EventTypeId);
        }

        // Приема само стойности от падащите менюта. Така мениджърът не може да запише събитие
        // за себе си или за чужд отдел, дори ако подправи заявката.
        private void ValidateChoices(WorkEventViewModel viewModel)
        {
            if (!string.IsNullOrEmpty(viewModel.EmployeeId) && !viewModel.Employees.Any(e => e.Value == viewModel.EmployeeId))
                ModelState.AddModelError(nameof(viewModel.EmployeeId), "Изберете служител от списъка.");

            if (viewModel.EventTypeId != null && !viewModel.EventTypes.Any(t => t.Value == viewModel.EventTypeId.ToString()))
                ModelState.AddModelError(nameof(viewModel.EventTypeId), "Изберете вид събитие от списъка.");

            if (ModelState.IsValid && _bonusService.IsYearLocked(viewModel.EmployeeId, viewModel.Date!.Value.Year))
                ModelState.AddModelError(nameof(viewModel.Date), $"Бонусът на служителя за {viewModel.Date.Value.Year} г. вече е одобрен и събитията за годината са заключени.");
        }

        // Записва събитието и обновява засегнатите бонуси.
        private void Save(WorkEvent entity, WorkEventViewModel viewModel)
        {
            string oldEmployeeId = entity.EmployeeId;
            int oldYear = entity.Date.Year;

            viewModel.MapTo(entity);
            EventType eventType = _context.EventTypes.Find(entity.EventTypeId)!;
            entity.TotalPoints = eventType.Points * entity.Quantity;

            if (entity.Id == 0)
                _context.WorkEvents.Add(entity);
            _context.SaveChanges();

            _bonusService.RecalculateYear(entity.EmployeeId, entity.Date.Year);

            // Ако са сменени служителят или годината, старият бонус също трябва да се обнови.
            if (oldEmployeeId != entity.EmployeeId || oldYear != entity.Date.Year)
                _bonusService.RecalculateYear(oldEmployeeId, oldYear);
        }

        private IQueryable<WorkEvent> Search(WorkEventTableViewModel model, IQueryable<WorkEvent> query)
        {
            if (!string.IsNullOrEmpty(model.EmployeeId))
                query = query.Where(e => e.EmployeeId == model.EmployeeId);
            if (model.EventTypeId.HasValue)
                query = query.Where(e => e.EventTypeId == model.EventTypeId.Value);
            return query;
        }

        // Накрая винаги се подрежда и по Id, за да не се разместват записите между страниците.
        private IQueryable<WorkEvent> OrderBy(WorkEventTableViewModel model, IQueryable<WorkEvent> query)
        {
            switch (model.SortOrder)
            {
                case "date":
                    return query.OrderBy(e => e.Date).ThenBy(e => e.Id);
                case "employee":
                    return query.OrderBy(e => e.Employee.FirstName).ThenBy(e => e.Employee.LastName).ThenBy(e => e.Id);
                case "-employee":
                    return query.OrderByDescending(e => e.Employee.FirstName).ThenByDescending(e => e.Employee.LastName).ThenBy(e => e.Id);
                case "points":
                    return query.OrderBy(e => e.TotalPoints).ThenBy(e => e.Id);
                case "-points":
                    return query.OrderByDescending(e => e.TotalPoints).ThenBy(e => e.Id);
                default:
                    model.SortOrder = "-date";
                    return query.OrderByDescending(e => e.Date).ThenByDescending(e => e.Id);
            }
        }
    }
}
