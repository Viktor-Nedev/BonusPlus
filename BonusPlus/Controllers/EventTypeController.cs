using BonusPlus.Common.Constants;
using BonusPlus.Data;
using BonusPlus.Data.Entities;
using BonusPlus.ViewModels.EventType;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BonusPlus.Controllers
{
    [Authorize(Roles = RoleNames.Administrator)]
    public class EventTypeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventTypeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Include е нужен, за да покажем колко пъти е използван всеки вид.
            List<EventType> eventTypes = _context.EventTypes
                .Include(t => t.WorkEvents)
                .OrderByDescending(t => t.IsActive)
                .ThenByDescending(t => t.Points)
                .ToList();
            return View(eventTypes);
        }

        public IActionResult Create()
        {
            return View(new EventTypeViewModel());
        }

        [HttpPost]
        public IActionResult Create(EventTypeViewModel viewModel)
        {
            ValidateName(viewModel);
            if (!ModelState.IsValid)
                return View(viewModel);

            var entity = new EventType();
            try
            {
                viewModel.MapTo(entity);
                _context.EventTypes.Add(entity);
                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                TempData["error"] = "Видът събитие не може да бъде добавен!";
                return View(viewModel);
            }

            TempData["success"] = $"Видът „{entity.Name}“ е добавен успешно!";
            return RedirectToAction("Index");
        }

        public IActionResult Update(int id)
        {
            EventType? entity = _context.EventTypes.Find(id);
            if (entity == null)
                return EventTypeNotFound();

            var viewModel = new EventTypeViewModel();
            viewModel.MapFrom(entity);
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Update(EventTypeViewModel viewModel)
        {
            EventType? entity = _context.EventTypes.Find(viewModel.Id);
            if (entity == null)
                return EventTypeNotFound();

            ValidateName(viewModel);
            if (!ModelState.IsValid)
                return View(viewModel);

            try
            {
                viewModel.MapTo(entity);
                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                TempData["error"] = "Промените не бяха записани!";
                return View(viewModel);
            }

            TempData["success"] = $"Видът „{entity.Name}“ е записан успешно!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            EventType? entity = _context.EventTypes.Find(id);
            if (entity == null)
                return EventTypeNotFound();

            if (_context.WorkEvents.Any(e => e.EventTypeId == id))
            {
                TempData["error"] = $"Видът „{entity.Name}“ вече е използван в събития и не може да бъде изтрит. Направете го неактивен.";
                return RedirectToAction("Index");
            }

            try
            {
                _context.EventTypes.Remove(entity);
                _context.SaveChanges();
                TempData["success"] = $"Видът „{entity.Name}“ е изтрит успешно!";
            }
            catch (DbUpdateException)
            {
                TempData["error"] = "Възникна грешка при изтриването!";
            }
            return RedirectToAction("Index");
        }

        // Не допуска два вида с едно и също име.
        private void ValidateName(EventTypeViewModel viewModel)
        {
            string name = (viewModel.Name ?? "").Trim();
            if (_context.EventTypes.Any(t => t.Name == name && t.Id != viewModel.Id))
                ModelState.AddModelError(nameof(viewModel.Name), "Вече има вид събитие с това име.");
        }

        private IActionResult EventTypeNotFound()
        {
            TempData["error"] = "Видът събитие не може да бъде намерен!";
            return RedirectToAction("Index");
        }
    }
}
