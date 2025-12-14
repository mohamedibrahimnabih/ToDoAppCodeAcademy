using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Data;
using ToDoApp.Models;
using ToDoApp.ViewModels;

namespace ToDoApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var requests =  _context.Requests.AsNoTracking().AsQueryable();

            requests = requests.Include(e => e.User);
            requests = requests.OrderByDescending(e => e.PublishAt);

            return View(requests.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            var users = _context.Users;
            ViewBag.Users = users.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(RequestVM requestVM)
        {
            Request request = new()
            {
                Title = requestVM.title,
                Description = requestVM.description,
                DeadLine = requestVM.deadLine,
                UserId = requestVM.userId,
            };

            _context.Requests.Add(request);
            _context.SaveChanges();

            #region Save Files in wwwroot & DB

            if (requestVM.files is not null && requestVM.files.Count > 0)
            {
                foreach (var item in requestVM.files)
                {
                    string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item.FileName);

                    string fileName = $"{DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss")}_{fileNameWithoutExtension}_{Guid.NewGuid().ToString()}{Path.GetExtension(item.FileName)}";

                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\files", fileName);

                    //if (!System.IO.File.Exists(filePath))
                    //    System.IO.File.Create(filePath);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        item.CopyTo(stream);
                    }

                    _context.RequestFiles.Add(new()
                    {
                        FileName = fileName,
                        RequestId = request.Id
                    });
                }
                _context.SaveChanges();
            }

            #endregion

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var request = _context.Requests.AsNoTracking().Include(e=>e.User).FirstOrDefault(e => e.Id == id);

            var requestFiles = _context.RequestFiles.Where(e=>e.RequestId == id);
            ViewBag.RequestFiles = requestFiles.ToList();

            return View(request);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
