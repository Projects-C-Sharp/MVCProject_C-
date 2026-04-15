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
    
    public IActionResult Edit(int id, User user)
    {
        
        return View();
    }
    
    public IActionResult Destroy()
    {
        return View();
    }
    
}