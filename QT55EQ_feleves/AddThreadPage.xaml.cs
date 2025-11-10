using QT55EQ_feleves.Models;
using QT55EQ_feleves.Services;

namespace QT55EQ_feleves
{
    public partial class AddThreadPage : ContentPage
    {
        private readonly DatabaseService _db;
        private string _selectedImagePath;

        public AddThreadPage()
        {
            InitializeComponent();
            _db = new DatabaseService(Path.Combine(FileSystem.AppDataDirectory, "forum.db3"));
        }

        private async void OnPickImageClicked(object sender, EventArgs e)
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Válassz egy képet",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                _selectedImagePath = result.FullPath;
                PreviewImage.Source = _selectedImagePath;
            }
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
                Longitude = location?.Longitude,
                UserName = string.IsNullOrWhiteSpace(UserNameEntry.Text) ? "Ismeretlen" : UserNameEntry.Text.Trim(),
                ImagePath = _selectedImagePath
            };

            await _db.SaveThreadAsync(thread);
            await DisplayAlert("Siker", "Thread elmentve!", "OK");
            await Navigation.PopAsync();
        }
    }
}