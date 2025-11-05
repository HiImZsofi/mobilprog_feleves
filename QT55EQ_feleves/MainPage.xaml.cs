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

        private async void OnSaveNoteClicked(object sender, EventArgs e)
        {
            string noteText = NoteEditor.Text?.Trim();
            if (string.IsNullOrEmpty(noteText))
            {
                await DisplayAlert("Hiba", "A jegyzet nem lehet üres!", "OK");
                return;
            }

            try
            {
                var location = await Geolocation.GetLastKnownLocationAsync()
                               ?? await Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium));

                if (location == null)
                {
                    await DisplayAlert("Hiba", "Nem sikerült lekérni a helyzetet.", "OK");
                    return;
                }

                var record = new LocationRecord
                {
                    Latitude = location.Latitude,
                    Longitude = location.Longitude,
                    Timestamp = DateTime.Now
                };

                await _databaseService.SaveLocationAsync(record);

                var note = new NoteRecord
                {
                    NoteText = noteText,
                    LocationRecordId = record.Id
                };

                await _databaseService.SaveNoteAsync(note);
                NoteEditor.Text = string.Empty;

                await LoadLocations();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hiba", ex.Message, "OK");
            }
        }

        private async Task LoadLocations()
        {
            var joined = await _databaseService.GetAllWithNotesAsync();

            var displayList = joined.Select(j => new NoteDisplayItem
            {
                Timestamp = j.Item1.Timestamp,
                Latitude = j.Item1.Latitude,
                Longitude = j.Item1.Longitude,
                NoteText = j.Item2?.NoteText ?? "(nincs jegyzet)"
            }).ToList();

            LocationsListView.ItemsSource = displayList;
        }
    }
}
