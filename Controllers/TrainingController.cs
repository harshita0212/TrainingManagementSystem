using Microsoft.AspNetCore.Mvc;
public class TrainingController : Controller
{
    private readonly FakeDbContext _context;

    public TrainingController(FakeDbContext context)

    {
        _context = context;
    }
    public IActionResult Index()
    {
        return View(_context.Trainings);
    }
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Create(Training training)
    {
        if (ModelState.IsValid)
        {
            training.Id = _context.Trainings.Count + 1;
            _context.Trainings.Add(training);
            return RedirectToAction("Index");
        }
        return View(training);
    }
    public IActionResult Details(int id)
    {
        var training = _context.Trainings.FirstOrDefault(t => t.Id == id);

        if (training == null)
            return NotFound();
        return View(training);
    }
}
