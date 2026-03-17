using Clinic_Queue_Management.Models;
using Microsoft.AspNetCore.Mvc;

public class PatientController : Controller
{
    private readonly ApiService _api;

    public PatientController(ApiService api)
    {
        _api = api;
    }

    public async Task<IActionResult> MyAppointments()
    {
        var data = await _api.GetAsync<List<Appointment>>("appointments/my");
        return View(data);
    }

    public IActionResult Book()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Book(BookAppointmentRequest req)
    {
        await _api.PostAsync<object>("appointments", req);
        return RedirectToAction("MyAppointments");
    }

    public async Task<IActionResult> Details(int id)
    {
        var data = await _api.GetAsync<Appointment>($"appointments/{id}");
        return View(data);
    }

    public async Task<IActionResult> Prescriptions()
    {
        var data = await _api.GetAsync<List<Prescription>>("prescriptions/my");
        return View(data);
    }

    public async Task<IActionResult> Reports()
    {
        var data = await _api.GetAsync<List<Report>>("reports/my");
        return View(data);
    }
}