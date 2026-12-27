using System.Security.Claims;
using ChangeGuard.Models;
using ChangeGuard.Service.Organisations;
using ChangeGuard.UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ChangeGuard.UI.Controllers;
[Authorize]
[Route("organisations/{organisationId:guid}/members")]
public sealed class MembersController(IOrganisationService organisations) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(Guid organisationId, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        try
        {
            var organisation = await organisations.GetForUserAsync(organisationId, userId, cancellationToken);
            if (organisation is null) return NotFound();
            ViewData["Organisation"] = organisation;
            return View(await organisations.GetMembersAsync(organisationId, userId, cancellationToken));
        }
        catch (UnauthorizedAccessException) { return NotFound(); }
    }

    [HttpGet("add")]
    public async Task<IActionResult> Add(Guid organisationId, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var organisation = await organisations.GetForUserAsync(organisationId, userId, cancellationToken);
        if (organisation is null) return NotFound();
        ViewData["Organisation"] = organisation;
        return View(new AddOrganisationMemberViewModel());
    }

    [HttpPost("add"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Guid organisationId, AddOrganisationMemberViewModel model, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var organisation = await organisations.GetForUserAsync(organisationId, userId, cancellationToken);
        if (organisation is null) return NotFound();
        ViewData["Organisation"] = organisation;
        if (!ModelState.IsValid) return View(model);
        try
        {
            await organisations.AddMemberByEmailAsync(organisationId, userId, model.Email, model.Role, cancellationToken);
            return RedirectToAction(nameof(Index), new { organisationId });
        }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (ArgumentException ex) { ModelState.AddModelError(string.Empty, ex.Message); return View(model); }
    }
}