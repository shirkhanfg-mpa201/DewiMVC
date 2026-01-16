using DewiMVC.Contexts;
using DewiMVC.Models;
using DewiMVC.ViewModels.PositionViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DewiMVC.Areas.Admin.Controllers;
[Area("Admin")]

public class PositionController(AppDbContext _context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var positions = await _context.Positions.Select(x => new PositionGetVM()
        {
            Id = x.Id,
            Name = x.Name,
        }).ToListAsync();
        return View(positions);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(PositionCreateVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        Position position = new Position()
        {
            Name = vm.Name,
        };

        await _context.Positions.AddAsync(position);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        var position = await _context.Positions.FindAsync(id);
        if (position == null)
        {
            return NotFound();
        }

        PositionUpdateVM vm = new PositionUpdateVM()
        {
            Id = position.Id,
            Name = position.Name,
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Update(PositionUpdateVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var postion = await _context.Positions.FirstOrDefaultAsync(x => x.Id == vm.Id);
        if (postion == null)
        {

            return NotFound();
        }

        postion.Name = vm.Name;

        _context.Positions.Update(postion);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var position = await _context.Positions.FindAsync(id);
        if (position == null)
        {
            return NotFound();
        }

        _context.Positions.Remove(position);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
