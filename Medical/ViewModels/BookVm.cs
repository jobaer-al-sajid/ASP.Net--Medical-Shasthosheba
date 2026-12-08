namespace Medical.ViewModels;

public class DayVm
{
    public DateTime Date { get; set; }
    public bool IsOff { get; set; }
}

public class SlotVm
{
    public string Time { get; set; } = "";    // "10:30" (form e jabe)
    public string Label { get; set; } = "";   // "10:30 AM" (screen e)
    public bool Available { get; set; }
}

public class BookVm
{
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = "";
    public int YearsExperience { get; set; }
    public decimal Fee { get; set; }

    public DateTime SelectedDate { get; set; }
    public List<DayVm> Days { get; set; } = new();
    public List<SlotVm> Slots { get; set; } = new();
}