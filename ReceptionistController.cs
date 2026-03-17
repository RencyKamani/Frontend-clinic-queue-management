using Clinic_Queue_Management.Models;
using Microsoft.AspNetCore.Mvc;

public class ReceptionistController : Controller
{
    private readonly ApiService _api;

    public ReceptionistController(ApiService api)
    {
        _api = api;
    }

    public async Task<IActionResult> Queue(string date)
    {
        if (string.IsNullOrEmpty(date))
            date = DateTime.Now.ToString("yyyy-MM-dd");

        var data = await _api.GetAsync<List<QueueEntry>>($"queue?date={date}");
        return View(data);
    }

    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var req = new QueueUpdateRequest
        {
            status = status
        };

        await _api.PatchAsync($"queue/{id}", req);
        return RedirectToAction("Queue");
    }
}