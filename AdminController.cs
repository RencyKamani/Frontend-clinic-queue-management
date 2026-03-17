using Clinic_Queue_Management.Models;
using Microsoft.AspNetCore.Mvc;

public class AdminController : Controller
{
    private readonly ApiService _api;

    public AdminController(ApiService api)
    {
        _api = api;
    }

    public async Task<IActionResult> Dashboard()
    {
        var users = await _api.GetAsync<List<User>>("admin/users");

        ViewBag.TotalUsers = users.Count;
        ViewBag.Doctors = users.Count(x => x.role == "doctor");
        ViewBag.Patients = users.Count(x => x.role == "patient");
        ViewBag.Receptionists = users.Count(x => x.role == "receptionist");

        return View();
    }

    public async Task<IActionResult> Users()
    {
        var data = await _api.GetAsync<List<User>>("admin/users");
        return View(data);
    }

    public IActionResult CreateUser()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(AdminCreateUserRequest req)
    {
        await _api.PostAsync<object>("admin/users", req);
        return RedirectToAction("Users");
    }
}