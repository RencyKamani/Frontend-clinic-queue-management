using Clinic_Queue_Management.Models;
using Microsoft.AspNetCore.Mvc;

public class DoctorController : Controller
{
    private readonly ApiService _api;

    public DoctorController(ApiService api)
    {
        _api = api;
    }

    public async Task<IActionResult> Queue()
    {
        var data = await _api.GetAsync<List<DoctorQueue>>("doctor/queue");
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> AddPrescription(int id, AddPrescriptionRequest req)
    {
        await _api.PostAsync<object>($"prescriptions/{id}", req);
        return RedirectToAction("Queue");
    }

    [HttpPost]
    public async Task<IActionResult> AddReport(int id, AddReportRequest req)
    {
        await _api.PostAsync<object>($"reports/{id}", req);
        return RedirectToAction("Queue");
    }
}