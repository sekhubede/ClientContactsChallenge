using System.Diagnostics;
using ClientContacts.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClientContacts.Web.Controllers;

/// <summary>Only the error page lives here; the home page is the client list.</summary>
public sealed class HomeController : Controller
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
