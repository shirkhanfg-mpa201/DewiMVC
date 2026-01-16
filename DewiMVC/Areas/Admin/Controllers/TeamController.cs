using DewiMVC.Contexts;
using DewiMVC.FileHelpers;
using DewiMVC.Models;
using DewiMVC.ViewModels.TeamViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Threading.Tasks;

namespace DewiMVC.Areas.Admin.Controllers;
[Area("Admin")]

public class TeamController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly string folderPath;

    public TeamController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
        folderPath = Path.Combine(_environment.WebRootPath, "assets", "img");
    }

    public async Task<IActionResult> Index()
    {
        var team = await _context.Teams.Select(x => new TeamGetVM()
        {

            Id = x.Id,
            FullName = x.FullName,
            ImageUrl = x.ImageUrl,
            PositionName = x.Position.Name
        }).ToListAsync();
        return View(team);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await SendPositionWIthViewBag();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(TeamCreateVM vm)
    {

        await SendPositionWIthViewBag();

        if (!ModelState.IsValid) return View(vm);

        var existingPosition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);

        if (!existingPosition) { ModelState.AddModelError("", "Position not fouund"); return View(vm); }

        if (vm.ImageUrl.CheckSize(2)) { ModelState.AddModelError("ImageUrl", "It must be lower than 2mb"); return View(vm); }
        if (!vm.ImageUrl.CheckType("image")) { ModelState.AddModelError("ImageUrl", "It must be image type"); return View(vm); }

        string uniqueFileName = await vm.ImageUrl.FileUploadAsync(folderPath);

        Team team = new Team()
        {
            FullName = vm.FullName,
            ImageUrl = uniqueFileName,
            PositionId = vm.PositionId
        };

        await _context.Teams.AddAsync(team);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));

    }
    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var team = await _context.Teams.FindAsync(id);

        if (team is null) { return NotFound(); }

        TeamUpdateVM updatedTeam = new TeamUpdateVM()
        {
            Id = team.Id,
            FullName = team.FullName,
            PositionId = team.PositionId

        };

        await SendPositionWIthViewBag();
        return View(updatedTeam);


    }

    [HttpPost]

    public async Task<IActionResult> Update(TeamUpdateVM vm)
    {
        await SendPositionWIthViewBag();
        if (!ModelState.IsValid) return View(vm);
        var team = await _context.Teams.FirstOrDefaultAsync(x => x.Id == vm.Id);
        if (team is null) { return NotFound(); }
        var existPosition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);

        if (!existPosition)
        {
            ModelState.AddModelError("", "Position not found");
            return View(vm);
        }


        if (vm.ImageUrl?.CheckSize(2)??false) { ModelState.AddModelError("ImageUrl", "Must be lower than 2"); return View(vm); }

        if (!vm.ImageUrl?.CheckType("image")??false) { ModelState.AddModelError("ImageUrl", "Must be image type"); return View(vm); }

        team.FullName = vm.FullName;
        team.PositionId = vm.PositionId;

        if (vm.ImageUrl is { }) {
            var uniqueFileName = await vm.ImageUrl.FileUploadAsync(folderPath);

            string deletedPath = Path.Combine(folderPath,team.ImageUrl);

            ExtensionMethods.DeletedFile(deletedPath);

            team.ImageUrl = uniqueFileName;
        }

        _context.Teams.Update(team);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));

    }


    public async Task<IActionResult> Delete(int id) {
        var deletedTeam = await _context.Teams.FindAsync(id);

        if (deletedTeam is null) return NotFound();

        _context.Teams.Remove(deletedTeam);
        _context.SaveChanges();

        string deletedPath = Path.Combine(folderPath, deletedTeam.ImageUrl);
        ExtensionMethods.DeletedFile(deletedPath);

        return RedirectToAction(nameof(Index));


    }

    private async Task SendPositionWIthViewBag()
    {
        var position = await _context.Positions.ToListAsync();
        ViewBag.Positions = position;
    }
}
