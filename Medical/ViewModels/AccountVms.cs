using System.ComponentModel.DataAnnotations;
using Medical.Models;

namespace Medical.ViewModels;

public class RegisterVm
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Required]
    [RegularExpression(@"^01[3-9]\d{8}$", ErrorMessage = "Phone must be like 01XXXXXXXXX")]
    public string Phone { get; set; } = "";

    [EmailAddress]
    public string? Email { get; set; }

    [Required, StringLength(100, MinimumLength = 6)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

public class LoginVm
{
    [Required]
    public string Identifier { get; set; } = "";

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public bool RememberMe { get; set; } = true;
}

public class PatientDashboardVm
{
    public string FullName { get; set; } = "";
    public string Guidance { get; set; } = "";
    public bool ShowHomeNurse { get; set; }
    public string NextVisitText { get; set; } = "";
    public List<DoctorProfile> TopDoctors { get; set; } = new();
}

public class QueueItemVm
{
    public string PatientName { get; set; } = "";
    public string AgeLabel { get; set; } = "";
    public string? Reason { get; set; }
    public int WaitingMinutes { get; set; }

    // Doctor portal update-er jonno (ekhon default value-e thakbe)
    public string PatientUserId { get; set; } = "";
    public string TimeText { get; set; } = "";
    public bool IsConfirmed { get; set; }
}

public class DoctorDashboardVm
{
    public string DoctorName { get; set; } = "";
    public int VisitsToday { get; set; }
    public double AvgReplyMinutes { get; set; }
    public double Rating { get; set; }
    public List<QueueItemVm> Queue { get; set; } = new();
}

public class DoctorListVm
{
    public Specialty Specialty { get; set; } = null!;
    public List<DoctorProfile> Doctors { get; set; } = new();
    public string Sort { get; set; } = "top";
    public int TopPickId { get; set; }
}