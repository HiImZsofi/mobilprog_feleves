using QT55EQ_feleves.Models;
using QT55EQ_feleves.Services;

namespace QT55EQ_feleves
{
    public partial class ThreadsListPage : ContentPage
    {
        private readonly DatabaseService _db;

        public ThreadsListPage()
        {
            InitializeComponent();
            string path = Path.Combine(FileSystem.AppDataDirectory, "forum.db3");
            _db = new DatabaseService(path);
            LoadThreads();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadThreads();
        }

        private async void LoadThreads(string search = "")
        {
            var threads = string.IsNullOrWhiteSpace(search)
                ? await _db.GetThreadsAsync()
                : await _db.SearchThreadsAsync(search);
            ThreadsView.ItemsSource = threads;
        }

        private void OnSearchChanged(object sender, TextChangedEventArgs e)
        {
            LoadThreads(e.NewTextValue);
        }

        private async void OnThreadTapped(object sender, TappedEventArgs e)
        {
            var thread = e.Parameter as ThreadRecord;
            if (thread != null)
                await Navigation.PushAsync(new ThreadDetailPage(thread));
        }

        private async void OnDeleteThreadClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var thread = button?.CommandParameter as ThreadRecord;

            if (thread == null)
                return;

            bool confirm = await DisplayAlert("Törlés", $"Biztosan törlöd a(z) '{thread.Title}' threadet?", "Igen", "Mégse");
            if (!confirm) return;

            await _db.DeleteThreadAsync(thread);
            LoadThreads();
        }
    }
}