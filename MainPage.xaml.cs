using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Networking;
using SQLite;

namespace MAD_Final_Assesment
{
    public partial class MainPage : ContentPage
    {
        SQLiteAsyncConnection _database = default!;
        bool isRecording = false;
        IDispatcherTimer _timer;
        string currentSessionId = string.Empty; // 当前录制的场次ID

        public MainPage()
        {
            InitializeComponent();
            InitDatabase();

            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromSeconds(3);
            _timer.Tick += (s, e) => UpdatePosition();
            _timer.Start();

            CheckNetworkStatus();
        }

        async void InitDatabase()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "Trips.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTableAsync<TripRecord>();
        }

        async void UpdatePosition()
        {
            try
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(5));
                var location = await Geolocation.Default.GetLocationAsync(request);

                if (location != null)
                {
                    lblLatitude.Text = location.Latitude.ToString("F6");
                    lblLongitude.Text = location.Longitude.ToString("F6");

                    if (isRecording)
                    {
                        var record = new TripRecord
                        {
                            TripId = entTripId.Text,
                            SessionId = currentSessionId, // 绑定当前场次
                            Latitude = location.Latitude,
                            Longitude = location.Longitude,
                            Timestamp = DateTime.Now
                        };
                        await _database.InsertAsync(record);
                    }
                }
            }
            catch { }
            CheckNetworkStatus();
        }

        private void CheckNetworkStatus()
        {
            var access = Connectivity.Current.NetworkAccess;
            lblConnectivity.Text = access == NetworkAccess.Internet ? "CONNECTED" : "DISCONNECTED";
            lblConnectivity.TextColor = access == NetworkAccess.Internet ? Colors.Green : Colors.Red;
        }

        private async void OnControlClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(entTripId.Text) || entTripId.Text.Length < 5)
            {
                lblValidationError.IsVisible = true;
                return;
            }
            lblValidationError.IsVisible = false;

            if (!isRecording)
            {
                // 【核心修改】开始时生成唯一场次ID（取前8位）
                currentSessionId = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
                isRecording = true;
                btnControl.Text = "STOP RECORDING";
                btnControl.BackgroundColor = Colors.Red;
            }
            else
            {
                isRecording = false;
                btnControl.Text = "START TRIP RECORDING";
                btnControl.BackgroundColor = Color.FromArgb("#2980B9");
                await DisplayAlert("Success", $"Trip {entTripId.Text} (Session: {currentSessionId}) has been saved.", "OK");
            }
        }

        private async void OnViewHistoryClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new HistoryPage(_database));
        }
    }
}