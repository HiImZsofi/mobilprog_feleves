using QT55EQ_feleves.Models;
using QT55EQ_feleves.Services;

namespace QT55EQ_feleves
{
    public partial class AddThreadPage : ContentPage
    {
        private readonly DatabaseService _db;

        public AddThreadPage()
        {
            InitializeComponent();
            string path = Path.Combine(FileSystem.AppDataDirectory, "forum.db3");
            _db = new DatabaseService(path);
        }

        private async void OnSaveThreadClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleEntry.Text) || string.IsNullOrWhiteSpace(ContentEditor.Text))
            {
                await DisplayAlert("Hiba", "Töltsd ki a címet és a tartalmat!", "OK");
                return;
            }

            var location = await Geolocation.GetLastKnownLocationAsync()
                           ?? await Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium));

            var thread = new ThreadRecord
            {
                Title = TitleEntry.Text.Trim(),
                Content = ContentEditor.Text.Trim(),
                Timestamp = DateTime.Now,
                Latitude = location?.Latitude,
                Longitude = location?.Longitude
            };

            await _db.SaveThreadAsync(thread);
            await DisplayAlert("Siker", "Thread elmentve!", "OK");
            await Navigation.PopAsync();
        }
    }
}