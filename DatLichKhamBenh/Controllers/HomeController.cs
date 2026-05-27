using System.Diagnostics;
using DatLichKhamBenh.Models;
using Microsoft.AspNetCore.Mvc;

namespace DatLichKhamBenh.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return RedirectToAction("BacSiKhamRang", "KhamChuaBenh");
    }

    public IActionResult Faq()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
