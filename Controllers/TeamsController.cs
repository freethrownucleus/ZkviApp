using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ZkviApp.Data;
using ZkviApp.Models;

namespace ZkviApp.Controllers
{
    public class TeamsController : Controller
    {
        private readonly ZkviAppContext _context;
        public TeamsController(ZkviAppContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var teams = _context.Teams.ToList();
            return View(teams);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Team team)
        {
            if (ModelState.IsValid)
            {   
                _context.Teams.Add(team);
                _context.SaveChanges();

                return RedirectToAction("Update");
            }
            return View(team);
        }

        public IActionResult Update()
        {
            var teams = _context.Teams.ToList();

            var lowestIndexesByTeam = new Dictionary<int, HashSet<int>>();
            var adjustedTotals = new Dictionary<int, int>();

            foreach (var t in teams)
            {
                var pts = t.Points;
              
                var indexedAll = pts.Select((p, i) => new { p, i }).ToList();

                // poredak ekipa nakon 12 kola, uzimajući u obzir tri najlošija rezultata
                var first12 = indexedAll.Where(x => x.i < 12).ToList();

                var threeLowest = first12
                    .OrderBy(x => x.p)
                    .ThenBy(x => x.i)
                    .Take(3)
                    .ToList();

                var lowestIndexes = threeLowest.Select(x => x.i).ToHashSet();
                var sumLowest = threeLowest.Sum(x => x.p);

                var adjustedTotal = pts.Sum() - sumLowest;

                t.Points = pts;

                lowestIndexesByTeam[t.Id] = lowestIndexes;
                adjustedTotals[t.Id] = adjustedTotal;
            }

            var ordered = teams.OrderByDescending(t => adjustedTotals[t.Id])
                               .ThenBy(t => t.Name)
                               .ToList();

            ViewBag.LowestIndexes = lowestIndexesByTeam;
            ViewBag.AdjustedTotals = adjustedTotals;

            return View(ordered);
        }

        [HttpGet]
        public IActionResult Points()
        {
            var teams = _context.Teams
                        .OrderBy(t => t.Name)
                        .ToList();

            ViewBag.Teams = new SelectList(teams, "Id", "Name");
            return View(new Team());
        }

        [HttpPost]
        public IActionResult Points(int Id, int Round, int PointsScored)
        {
            var team = _context.Teams.FirstOrDefault(t => t.Id == Id);

            team.Points[Round - 1] = PointsScored;

            _context.Teams.Update(team);
            _context.SaveChanges();

            return RedirectToAction("Update");
        }

        [HttpGet]
        public IActionResult Delete()
        {
            var teams = _context.Teams
                                .OrderBy(t => t.Name)
                                .ToList();

            ViewBag.Teams = new SelectList(teams, "Id", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Delete(Team team)
        {
            
            _context.Teams.Remove(team);
            _context.SaveChanges();
            
            return RedirectToAction("Update");
        }
    }
}
