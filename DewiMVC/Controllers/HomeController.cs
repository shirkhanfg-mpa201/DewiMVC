using System.Diagnostics;
using System.Threading.Tasks;
using DewiMVC.Contexts;
using DewiMVC.Models;
using DewiMVC.ViewModels.TeamViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DewiMVC.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {

        public async Task<IActionResult> Index()
        {
            var team = await _context.Teams.Select(x => new TeamGetVM()
            {
                FullName=x.FullName,
                ImageUrl=x.ImageUrl,
                PositionName=x.Position.Name

            }).ToListAsync();
            return View(team);
        }


    }
}
