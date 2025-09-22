using Cinematic_Assets_Management.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Cinematic_Assets_Management.Areas.Visitor.Controllers
{
    [Area(SD.VisitorArea)]
    public class ActorController : Controller
    {
        private readonly IRepository<Actor> _actorRepository;
        private readonly IRepository<ActorMovies> _actorMovies;

        public ActorController(IRepository<Actor> actorRepository,IRepository<ActorMovies> actorMovies)
        {
            _actorRepository = actorRepository;
            _actorMovies = actorMovies;
        }


        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Details(int id )
        {
            //var actor = _context.Actors.Include(e => e.ActorMovies).ThenInclude(e => e.Movie).FirstOrDefault(e=>e.Id==id);

            var actor = await _actorRepository.GetOneAsync(e => e.Id == id);
            var movie = await _actorMovies.GetAsync(e => e.ActorId == id, includes: [e=>e.Movie]);
            ActorsData actorData=new ActorsData()
            {
                Actor= actor,
                ActorMovies= movie
            };
            return View(actorData);
        }
    }
}
