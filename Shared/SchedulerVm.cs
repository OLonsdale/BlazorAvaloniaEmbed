
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;

namespace Shared;
public partial class SchedulerVm : INotifyPropertyChanged
{
    string _selectedMachine = "Lathe";
    DateTime _start = DateTime.Today.AddHours(8);
    DateTime _end   = DateTime.Today.AddHours(10);

    public ObservableCollection<string> Machines { get; } = new(["Lathe","Mill","CNC","Press"]);

    public string SelectedMachine { get => _selectedMachine; set { if (value==_selectedMachine) return; _selectedMachine=value; OnPropertyChanged(); } }
    public DateTime Start { get => _start; set { if (value==_start) return; _start=value; OnPropertyChanged(); OnPropertyChanged(nameof(StartDate)); OnPropertyChanged(nameof(StartTime)); } }
    public DateTime End   { get => _end;   set { if (value==_end)   return; _end=value;   OnPropertyChanged(); OnPropertyChanged(nameof(EndDate));   OnPropertyChanged(nameof(EndTime));   } }

    public DateTimeOffset? StartDate { get => new(Start); set { if (value is null) return; Start = value.Value.Date + Start.TimeOfDay; } }
    public TimeSpan?       StartTime { get => Start.TimeOfDay;      set { if (value is null) return; Start = Start.Date + value.Value; } }
    public DateTimeOffset? EndDate   { get => new(End);   set { if (value is null) return; End   = value.Value.Date + End.TimeOfDay; } }
    public TimeSpan?       EndTime   { get => End.TimeOfDay;        set { if (value is null) return; End   = End.Date + value.Value; } }

    public event PropertyChangedEventHandler? PropertyChanged;
    void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? n=null)
        => PropertyChanged?.Invoke(this, new(n));
}