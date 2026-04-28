using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using test.Interfaces;
using test.Models;
using test.Services;

namespace test.Controllers;

public class UserController : Controller, ICruController<User>
{
    private readonly UserService _service;

    public UserController(UserService service)
    {
        _service = service;
    }
    
    public async Task<IActionResult> Index()
    {
        var users = await _service.GetAllAsync();
        return View(users);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(User entity)
    {
        if (ModelState.IsValid)
        {
            _service.Create(entity);
            return RedirectToAction("Index");
        }

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        try
        {
            var user = await _service.GetByIdAsync(id);
            return View(user);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Update(User entity)
    {
        if (!ModelState.IsValid)
            return View(entity);

        try
        {
            await _service.UpdateAsync(entity);
            return RedirectToAction("Index");
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(entity);
        }
    }
}