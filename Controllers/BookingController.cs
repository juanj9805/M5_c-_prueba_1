using Microsoft.AspNetCore.Mvc;
using test.Interfaces;
using test.Models;
using test.Services;

namespace test.Controllers;

public class BookingController : Controller, ICruController<Booking>
{
    private readonly BookingService _service;

    public BookingController(BookingService service)
    {
        _service = service;
    }
    
    public async Task<IActionResult> Index()
    {
        var bookings = await _service.GetAllAsync();
        return View(bookings);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Booking entity)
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
            var booking = await _service.GetByIdAsync(id);
            return View(booking);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Update(Booking entity)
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