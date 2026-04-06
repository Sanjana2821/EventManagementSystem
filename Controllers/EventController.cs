using EventManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

public class EventController : Controller
{
    private readonly AppDbContext _context;

    public EventController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult SaveEvent([FromBody] Event model)
    {
        _context.Events.Add(model);
        _context.SaveChanges();

        return Json(new { success = true });
    }
}