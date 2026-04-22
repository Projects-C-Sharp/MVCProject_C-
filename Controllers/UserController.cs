using Microsoft.AspNetCore.Mvc;
using MVCProject.Data;
using MVCProject.Models;
using MVCProject.Services;

namespace MVCProject.Controllers;

public class UserController : Controller
{
    private readonly UserService _userService;
    public UserController(UserService userService)
    {
        _userService = userService;
    }
    
    // views, json, xml SOAP
    public IActionResult Index()
    {
        var response = _userService.GetAllUsers();
        return View(response.Data);
    }
    
    public IActionResult Details(int id)
    {
        var response = _userService.GetUserById(id);
        return View(response.Data);
    }
    
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(User user)
    {
        var newUser = _userService.CreateUser(user);
        if (newUser.Success.HasValue && newUser.Success.Value)
        {
            TempData["Message"] = newUser.Message;
            return RedirectToAction("Index");
        }
        TempData["Message"] = newUser.Message;
        return RedirectToAction("Create");
    }
    public IActionResult Edit(int id)
    {
        var response = _userService.GetUserById(id);
        if (response.Success != true)
        {
            TempData["Message"] = response.Message;
            return RedirectToAction("Index");
        }
        return View(response.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(User user)
    {
        var updatedUser = _userService.UpdateUser(user);
        if (updatedUser.Success ?? false)
        {
            TempData["Message"] = updatedUser.Message;
            return RedirectToAction("Index");
        }
        TempData["Message"] = updatedUser.Message;
        return View(user);
    }

    public IActionResult Destroy(int id)
    {
        var response = _userService.GetUserById(id);
        if (!(response.Success ?? false))
        {
            TempData["Message"] = response.Message;
            return RedirectToAction("Index");
        }
        return View(response.Data);
    }

    [HttpPost, ActionName("Destroy")]
    [ValidateAntiForgeryToken]
    public IActionResult DestroyConfirmed(int id)
    {
        var deletedUser = _userService.DeleteUser(id);
        TempData["Message"] = deletedUser.Message;
        return RedirectToAction("Index");
    }
    
}