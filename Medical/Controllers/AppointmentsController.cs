using System.Globalization;
using Medical.Data;
using Medical.Models;
using Medical.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical.Controllers;

[Authorize(Roles = "Patient")]
[Route("book")]
public class AppointmentsController : Controller
{
    // Bangladesh = UTC+6 (DST nai)
    private static readonly TimeSpan BdOffset = TimeSpan.FromHours(6);
    private const int OpenHour = 10;      // shokal 10:00
    private const int CloseHour = 18;     // shondhya 6:00
    private const int SlotMinutes = 30;
    private const int DaysAhead = 7;

    private static DateTime BdNow => DateTime.UtcNow + BdOffset;
    private static bool IsOffDay(DateTime d) => d.DayOfWeek == DayOfWeek.Friday;

    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _um;

    public AppointmentsController(AppDbContext db, UserManager<ApplicationUser> um)
    {
        _db = db;
        _um = um;
    }

    // GET /book/5?date=2026-12-03
    [HttpGet("{doctorId:int}")]
    public async Task<IActionResult> Index(int doctorId, string? date)
    {
        var me = _um.GetUserId(User)!;

        DateTime? picked = null;
        if (DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                   DateTimeStyles.None, out var p))
            picked = p.Date;

        var vm = await BuildVm(doctorId, picked, me);
        if (vm == null) return NotFound();
        return View("Book", vm);
    }

    // POST /book/5
    [HttpPost("{doctorId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int doctorId, string? date, string? time, string? reason)
    {
        var me = _um.GetUserId(User)!;

        if (!DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                    DateTimeStyles.None, out var day) ||
            !DateTime.TryParseExact(time, "HH:mm", CultureInfo.InvariantCulture,
                                    DateTimeStyles.None, out var t))
        {
            TempData["Error"] = "Date ar time select koro.";
            return RedirectToAction(nameof(Index), new { doctorId });
        }

        var local = day.Date + t.TimeOfDay;
        var today = BdNow.Date;

        bool valid =
            local > BdNow &&
            day.Date <= today.AddDays(DaysAhead - 1) &&
            !IsOffDay(day) &&
            t.TimeOfDay.TotalMinutes >= OpenHour * 60 &&
            t.TimeOfDay.TotalMinutes < CloseHour * 60 &&
            t.Minute % SlotMinutes == 0;

        if (!valid)
        {
            TempData["Error"] = "Ei shomoy ta thik na. Onno slot bachho.";
            return RedirectToAction(nameof(Index), new { doctorId });
        }

        if (!await _db.DoctorProfiles.AnyAsync(d => d.Id == doctorId))
            return NotFound();

        var utc = local - BdOffset;
        var dayStr = day.ToString("yyyy-MM-dd");

        // Slot faka kina
        var taken = await _db.Appointments.AnyAsync(a =>
            a.DoctorProfileId == doctorId &&
            a.ScheduledAtUtc == utc &&
            a.Status != AppointmentStatus.Cancelled);

        // Patient er nijer onno booking ei shomoy e ache kina
        var myBusy = await _db.Appointments.AnyAsync(a =>
            a.PatientId == me &&
            a.ScheduledAtUtc == utc &&
            a.Status != AppointmentStatus.Cancelled);

        if (taken || myBusy)
        {
            TempData["Error"] = taken
                ? "Slot ta ekhon booked hoye geche. Onno time bachho."
                : "Ei shomoy e tomar onno ekta appointment ache.";
            return RedirectToAction(nameof(Index), new { doctorId, date = dayStr });
        }

        reason = (reason ?? "").Trim();
        if (reason.Length > 500) reason = reason.Substring(0, 500);

        var appt = new Appointment
        {
            PatientId = me,
            DoctorProfileId = doctorId,
            Reason = reason,
            Status = AppointmentStatus.Confirmed,   // slot faka chilo, tai approved
            ScheduledAtUtc = utc,
            CreatedAtUtc = DateTime.UtcNow
        };
        _db.Appointments.Add(appt);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // duijon ek sathe click korle database-er unique index ekjon ke rokhe dey
            TempData["Error"] = "Slot ta ekhon booked hoye geche. Onno time bachho.";
            return RedirectToAction(nameof(Index), new { doctorId, date = dayStr });
        }

        return RedirectToAction(nameof(Done), new { id = appt.Id });
    }

    // GET /book/done/12
    [HttpGet("done/{id:int}")]
    public async Task<IActionResult> Done(int id)
    {
        var me = _um.GetUserId(User)!;

        var appt = await _db.Appointments
            .Include(a => a.DoctorProfile).ThenInclude(d => d.User)
            .FirstOrDefaultAsync(a => a.Id == id && a.PatientId == me);

        if (appt == null) return NotFound();
        return View(appt);
    }

    private async Task<BookVm?> BuildVm(int doctorId, DateTime? picked, string me)
    {
        var doc = await _db.DoctorProfiles
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.Id == doctorId);
        if (doc == null) return null;

        var today = BdNow.Date;

        var days = new List<DayVm>();
        for (int i = 0; i < DaysAhead; i++)
        {
            var d = today.AddDays(i);
            days.Add(new DayVm { Date = d, IsOff = IsOffDay(d) });
        }

        var firstOpen = days.First(x => !x.IsOff).Date;
        var selected = (picked.HasValue &&
                        picked.Value >= today &&
                        picked.Value <= today.AddDays(DaysAhead - 1) &&
                        !IsOffDay(picked.Value))
                        ? picked.Value : firstOpen;

        var startUtc = selected - BdOffset;
        var endUtc = startUtc.AddDays(1);

        var doctorTaken = await _db.Appointments
            .Where(a => a.DoctorProfileId == doctorId &&
                        a.Status != AppointmentStatus.Cancelled &&
                        a.ScheduledAtUtc >= startUtc && a.ScheduledAtUtc < endUtc)
            .Select(a => a.ScheduledAtUtc!.Value)
            .ToListAsync();

        var myTaken = await _db.Appointments
            .Where(a => a.PatientId == me &&
                        a.Status != AppointmentStatus.Cancelled &&
                        a.ScheduledAtUtc >= startUtc && a.ScheduledAtUtc < endUtc)
            .Select(a => a.ScheduledAtUtc!.Value)
            .ToListAsync();

        var busy = new HashSet<DateTime>(doctorTaken);
        busy.UnionWith(myTaken);

        var now = BdNow;
        var slots = new List<SlotVm>();
        for (int m = OpenHour * 60; m < CloseHour * 60; m += SlotMinutes)
        {
            var local = selected.AddMinutes(m);
            var utc = local - BdOffset;
            slots.Add(new SlotVm
            {
                Time = local.ToString("HH:mm", CultureInfo.InvariantCulture),
                Label = local.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                Available = local > now && !busy.Contains(utc)
            });
        }

        return new BookVm
        {
            DoctorId = doc.Id,
            DoctorName = doc.User.FullName ?? "Doctor",
            YearsExperience = doc.YearsExperience,
            Fee = doc.Fee,
            SelectedDate = selected,
            Days = days,
            Slots = slots
        };
    }
}