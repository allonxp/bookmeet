using Microsoft.AspNetCore.Mvc;
using MeetingBooking.Models;

namespace MeetingBooking.Controllers;

public class HomeController : Controller
{
    private readonly IBookingStore _store;
    public HomeController(IBookingStore store) => _store = store;

    public IActionResult Index()
    {
        ViewBag.List = _store.GetAll();
        return View();
    }

    public IActionResult Book() => View();

    [HttpPost]
    public IActionResult Book(Booking model)
    {
        if (!ModelState.IsValid) return View(model);

        bool success = _store.Add(model);
        if (success)
            TempData["Msg"] = "預約成功！";
        else
            TempData["Msg"] = "時段衝突，無法預約！";

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        _store.Delete(id);
        return RedirectToAction("Index");
    }
}
