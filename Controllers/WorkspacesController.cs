using EduTrack360.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduTrack360.Models;
using EduTrack360.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace EduTrack360.Controllers;

public class WorkspacesController : Controller
{
    private readonly ApplicationDbContext _context;

    public WorkspacesController(
        ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        int? domainId)
    {
        var query = _context.StudyWorkspaces
            .Include(x => x.PreparationDomain)
            .Include(x => x.PreparationOption)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Name.Contains(search));
        }

        if (domainId.HasValue)
        {
            query = query.Where(x =>
                x.PreparationDomainId == domainId.Value);
        }

        var workspaces = await query
            .OrderBy(x => x.Name)
            .ToListAsync();

        return View(workspaces);
    }
    [HttpGet("workspace/demo/{id:int}")]
    public IActionResult RoutingDemo(int id)
    {
        return Content($"Workspace ID: {id}");
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadDropdownsAsync();

        return View(new WorkspaceFormViewModel());
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
    WorkspaceFormViewModel model)
    {
        await ValidatePreparationAsync(model);

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();

            return View(model);
        }

        var workspace = new StudyWorkspace();

        ApplyForm(workspace, model);

        _context.StudyWorkspaces.Add(workspace);

        await _context.SaveChangesAsync();

        TempData["Success"] =
            "Study workspace created successfully.";

        return RedirectToAction(nameof(Index));
    }
    private async Task LoadDropdownsAsync()
    {
        ViewBag.DomainRows = await _context.PreparationDomains
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync();

        ViewBag.OptionRows = await _context.PreparationOptions
            .Include(x => x.PreparationDomain)
            .Where(x => x.IsActive &&
                        x.PreparationDomain!.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }
    private async Task ValidatePreparationAsync(
    WorkspaceFormViewModel model)
    {
        var domainExists = await _context.PreparationDomains
            .AnyAsync(x =>
                x.Id == model.PreparationDomainId &&
                x.IsActive);

        if (!domainExists)
        {
            ModelState.AddModelError(
                nameof(model.PreparationDomainId),
                "Select a valid preparation domain.");

            return;
        }

        if (model.PreparationOptionId.HasValue)
        {
            var optionExists = await _context.PreparationOptions
                .AnyAsync(x =>
                    x.Id == model.PreparationOptionId.Value &&
                    x.PreparationDomainId ==
                        model.PreparationDomainId &&
                    x.IsActive);

            if (!optionExists)
            {
                ModelState.AddModelError(
                    nameof(model.PreparationOptionId),
                    "The selected option does not belong to this domain.");
            }

            if (!string.IsNullOrWhiteSpace(model.CustomOptionName))
            {
                ModelState.AddModelError(
                    nameof(model.CustomOptionName),
                    "Use a listed option or a custom option, not both.");
            }
        }
        else if (string.IsNullOrWhiteSpace(model.CustomOptionName))
        {
            ModelState.AddModelError(
                nameof(model.CustomOptionName),
                "Enter a custom specialization when choosing Other.");
        }

    }
    private static void ApplyForm(
    StudyWorkspace workspace,
    WorkspaceFormViewModel model)
    {
        workspace.Name = model.Name.Trim();
        workspace.Description = model.Description?.Trim();
        workspace.Goal = model.Goal?.Trim();
        workspace.StartDate = model.StartDate;
        workspace.TargetDate = model.TargetDate;
        workspace.IsActive = model.IsActive;

        workspace.PreparationDomainId =
            model.PreparationDomainId;

        workspace.PreparationOptionId =
            model.PreparationOptionId;

        workspace.CustomOptionName =
            model.PreparationOptionId.HasValue
                ? null
                : model.CustomOptionName?.Trim();
    }
}