using QT55EQ_feleves.Models;
using QT55EQ_feleves.Services;

namespace QT55EQ_feleves
{
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseService _databaseService;

        public MainPage()
        {
            InitializeComponent();

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "locations.db3");
            _databaseService = new DatabaseService(dbPath);

            LoadLocations();
        }

        private async void OnSaveLocationClicked(object sender, EventArgs e)
        {
            try
            {
                var location = await Geolocation.GetLastKnownLocationAsync();

                if (location == null)
                    location = await Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium));

                if (location != null)
                {
                    var record = new LocationRecord
                    {
                        Latitude = location.Latitude,
                        Longitude = location.Longitude,
                        Timestamp = DateTime.Now
                    };

                    await _databaseService.SaveLocationAsync(record);
                    await LoadLocations();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hiba", ex.Message, "OK");
            }
        }

        private async Task LoadLocations()
        {
            var records = await _databaseService.GetLocationsAsync();
            LocationsListView.ItemsSource = records.OrderByDescending(r => r.Timestamp).ToList();
        }
    }
}
