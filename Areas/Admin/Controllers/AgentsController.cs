using Bilet17.DAL.Contexts;
using Microsoft.AspNetCore.Mvc;

namespace Bilet17.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AgentsController : Controller
    {


        private readonly AppDbContext _context;

        public AgentsController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}