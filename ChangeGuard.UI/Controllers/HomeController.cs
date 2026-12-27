using Microsoft.AspNetCore.Mvc;
namespace ChangeGuard.UI.Controllers;
public sealed class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Error() => View();
}