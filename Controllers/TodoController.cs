using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using AspNetCoreTodo.Services;
using AspNetCoreTodo.Models;

namespace AspNetCoreTodo.Controllers
{
    [Authorize]
    public class TodoController : Controller
    {
        private readonly ITodoItemService _todoItemService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TodoController(ITodoItemService todoItemService, UserManager<ApplicationUser> userManager)
        {
            _todoItemService = todoItemService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            var items = await _todoItemService.GetIncompleteItemsAsync(currentUser);

            var model = new TodoViewModel() { Items = items };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddItem(TodoItem newItem)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            var successful = await _todoItemService.AddItemAsync(newItem, currentUser);
            if (!successful) return BadRequest("Could not add item.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> MarkDone(Guid id)
        {
            if (id == Guid.Empty) return RedirectToAction("Index");

            var successful = await _todoItemService.MarkDoneAsync(id);
            if (!successful) return BadRequest("Could not mark item as done.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> EditItem(TodoItem editedItem)
        {
            var successful = await _todoItemService.UpdateItemAsync(editedItem);
            if (!successful) return BadRequest("Could not update item.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteItem(Guid id)
        {
            if (id == Guid.Empty) return RedirectToAction("Index");

            var successful = await _todoItemService.DeleteItemAsync(id);
            if (!successful) return BadRequest("Could not delete item.");
            return RedirectToAction("Index");
        }
    }
}