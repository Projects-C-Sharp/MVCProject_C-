using Microsoft.AspNetCore.Mvc;
using MVCProject.Data;
using MVCProject.Models;

namespace MVCProject.Controllers;

public class UserController : Controller
{
    private readonly MysqlDbContext _context;

    public UserController(MysqlDbContext context)
    {
        _context = context;
    }
    
    // views, json, xml SOAP
    public IActionResult Index()
    {
        var users = _context.users.ToList();
        return View(users);
    }
    
    public IActionResult Details(int id)
    {
        var user = _context.users.Find(id);
        return View(user);
    }
    
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(User user)
    {
        if (ModelState.IsValid)
        {
            _context.users.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        return View(user);
    }
    
    // GET
    public IActionResult Edit(int id)
    {
        var user = _context.users.Find(id);
        return View(user);
    }

    // POST
    [HttpPost]
    public IActionResult Edit(User user)
    {
        _context.users.Update(user);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
    
    
    // GET
    public IActionResult Destroy(int id)
    {
        var user = _context.users.Find(id);
        return View(user);
    }

    // POST
    [HttpPost, ActionName("DeleteConfirmed")]
    public IActionResult DestroyConfirmed(int id)
    {
        var user = _context.users.Find(id);
        _context.users.Remove(user);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
    
}