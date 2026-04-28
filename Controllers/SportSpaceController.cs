using Microsoft.AspNetCore.Mvc;
using test.Interfaces;
using test.Models;
using test.Services;

namespace test.Controllers;

public class SportSpaceController : Controller, ICruController<SportSpace>
{
    private readonly SportSpaceService _service;

    public SportSpaceController(SportSpaceService service)
    {
        _service = service;
    }
    
    public async Task<IActionResult> Index()
    {
        var sportSpaces = await _service.GetAllAsync();
        return View(sportSpaces);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(SportSpace entity)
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
            var sportSpace = await _service.GetByIdAsync(id);
            return View(sportSpace);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Update(SportSpace entity)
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