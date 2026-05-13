using Bilet17.DAL.Contexts;
using Microsoft.AspNetCore.Mvc;

namespace Bilet17.Areas.Admin.Controllers
{


    [Area("Admin")]
    public class DashBoardController : Controller
    {


        private readonly AppDbContext _context;

        public DashBoardController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
