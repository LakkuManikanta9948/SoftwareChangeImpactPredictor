using System.Security.Claims;
using ChangeGuard.Service.Organisations;
using ChangeGuard.UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ChangeGuard.UI.Controllers;
[Authorize]
public sealed class OrganisationsController(IOrganisationService organisations) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return View(await organisations.GetForUserAsync(userId, cancellationToken));
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateOrganisationViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateOrganisationViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        try
        {
            await organisations.CreateAsync(userId, model.Name, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(model.Name), ex.Message);
            return View(model);
        }
    }
}