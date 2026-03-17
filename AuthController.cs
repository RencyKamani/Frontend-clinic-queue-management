using Clinic_Queue_Management.Models;
using Microsoft.AspNetCore.Mvc;

public class AuthController : Controller
{
    private readonly ApiService _api;

    public AuthController(ApiService api)
    {
        _api = api;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var req = new
        {
            email = email,
            password = password
        };

        var res = await _api.PostAsync<AuthResponse>("auth/login", req);

        if (res != null && res.token != null)
        {
            HttpContext.Session.SetString("JWToken", res.token);
            HttpContext.Session.SetString("Role", res.user.role);

            return RedirectToAction("RedirectByRole");
        }

        ViewBag.Error = "Invalid Login";
        return View();
    }

    public IActionResult RedirectByRole()
    {
        var role = HttpContext.Session.GetString("Role");

        if (role == "admin")
            return RedirectToAction("Dashboard", "Admin");

        if (role == "patient")
            return RedirectToAction("MyAppointments", "Patient");

        if (role == "doctor")
            return RedirectToAction("Queue", "Doctor");

        if (role == "receptionist")
            return RedirectToAction("Queue", "Receptionist");

        return RedirectToAction("Login");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}