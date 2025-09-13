using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.AspNetCore.SignalR.Client;

namespace CalendarClientWPF;

public partial class MainWindow : Window
{
    private readonly HttpClient _http = new HttpClient { BaseAddress = new Uri("http://localhost:5000") };
    private HubConnection? _hub;
    public ObservableCollection<AppointmentView> Appointments { get; } = new();

    public MainWindow()
    {
        InitializeComponent();
        AppointmentsList.ItemsSource = Appointments;
        InitSignalR();
        _ = LoadAppointments();
    }

    private async void InitSignalR()
    {
        _hub = new HubConnectionBuilder()
            .WithUrl("http://localhost:5000/hubs/calendar")
            .WithAutomaticReconnect()
            .Build();

        _hub.On<object>("ReceiveAppointment", (obj) =>
        {
            // For demo, simply refresh
            Dispatcher.Invoke(async () =>
            {
                StatusText.Text = "Status: Received push, refreshing...";
                await LoadAppointments();
            });
        });

        try
        {
            await _hub.StartAsync();
            StatusText.Text = "Status: Connected to server hub";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Status: Hub connection failed: " + ex.Message;
        }
    }

    private async Task LoadAppointments()
    {
        try
        {
            var list = await _http.GetFromJsonAsync<AppointmentView[]> ("api/sync/appointments");
            Appointments.Clear();
            if (list != null)
                foreach (var a in list) Appointments.Add(a);
            StatusText.Text = "Status: Loaded appointments";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Status: Load failed: " + ex.Message;
        }
    }

    private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        await LoadAppointments();
    }

    private async void BtnCreate_Click(object sender, RoutedEventArgs e)
    {
        var dto = new AppointmentView
        {
            Title = "New Demo " + DateTime.UtcNow.ToString("s"),
            Description = "Created from client",
            StartUtc = DateTime.UtcNow.AddMinutes(10),
            EndUtc = DateTime.UtcNow.AddMinutes(40)
        };
        try
        {
            var resp = await _http.PostAsJsonAsync("api/sync/appointments", dto);
            if (resp.IsSuccessStatusCode)
            {
                StatusText.Text = "Status: Created appointment, refreshing...";
                await LoadAppointments();
            }
            else
            {
                StatusText.Text = "Status: Create failed: " + resp.StatusCode;
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = "Status: Create failed: " + ex.Message;
        }
    }
}

public class AppointmentView
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime LastModifiedUtc { get; set; }
    public int Version { get; set; }
}
