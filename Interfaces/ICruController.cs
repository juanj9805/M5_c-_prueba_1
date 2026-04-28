using Microsoft.AspNetCore.Mvc;

namespace test.Interfaces;

public interface ICruController<T> where T : class
{
    Task<IActionResult> Index();
    IActionResult Create();
    IActionResult Create (T entity);
    Task<IActionResult> Update(int id);
    Task<IActionResult> Update(T entity);
}