using Microsoft.AspNetCore.Mvc;
using UserManagement.Web.Models;
using UserManagement.Web.Services;

namespace UserManagement.Web.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUserRepository _repository;

        public UsersController(IUserRepository repository)
        {
            _repository = repository;
        }

        // Страница со списком пользователей
        public IActionResult Index() => View(_repository.GetAll());

        // Страница создания (GET)
        public IActionResult Create() => View();

        // Обработка создания (POST)
        [HttpPost]
        public IActionResult Create(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name))
            {
                ModelState.AddModelError("", "Name cannot be empty");
                return View(user);
            }
            _repository.Add(user);
            return RedirectToAction(nameof(Index));
        }

        // Страница редактирования (GET)
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound("Invalid ID");
            var user = _repository.GetById(id.Value);
            if (user == null) return NotFound("User not found");
            return View(user);
        }

        // Обработка редактирования (POST)
        [HttpPost]
        public IActionResult Edit(User user)
        {
            if (_repository.GetById(user.Id) == null) return BadRequest();
            _repository.Update(user);
            return RedirectToAction(nameof(Index));
        }

        // Удаление (POST)
        [HttpPost]
        public IActionResult Delete(int id)
        {
            _repository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}