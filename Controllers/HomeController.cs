using Bilet17.DAL.Contexts;
using Bilet17.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bilet17.Controllers
{
    public class HomeController : Controller
    {
        public readonly AppDbContext _dbContext;

        public HomeController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }



        public IActionResult Index()
        {

            List<Agent> agents = new List<Agent>();

            agents.Add(new Agent()
            {
                FullName ="abubu",
                Designation ="labubu",
                Description="gugu",
                ImgUrl= "https://images.meme-arsenal.com/09f99fd5c08be90bc19a637903b4f734.jpg"
            });

            agents.Add(new Agent()
            {
                FullName = "abubu",
                Designation = "labubu",
                Description = "gugu",
                ImgUrl = "https://images.meme-arsenal.com/09f99fd5c08be90bc19a637903b4f734.jpg"
            });

            agents.Add(new Agent()
            {
                FullName = "abubu",
                Designation = "labubu",
                Description = "gugu",
                ImgUrl = "https://images.meme-arsenal.com/09f99fd5c08be90bc19a637903b4f734.jpg"
            });


            _dbContext.AddRange(agents);
            _dbContext.SaveChanges();

            return View(agents);
        }
    }
}
