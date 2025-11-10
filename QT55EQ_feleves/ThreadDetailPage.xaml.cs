using QT55EQ_feleves.Models;
using QT55EQ_feleves.Services;

namespace QT55EQ_feleves
{
    public partial class ThreadDetailPage : ContentPage
    {
        private readonly DatabaseService _db;
        private readonly ThreadRecord _thread;

        public ThreadDetailPage(ThreadRecord thread)
        {
            InitializeComponent();
            _thread = thread;
            string path = Path.Combine(FileSystem.AppDataDirectory, "forum.db3");
            _db = new DatabaseService(path);

            TitleLabel.Text = thread.Title;
            ContentLabel.Text = thread.Content;
            DateLabel.Text = $"{thread.Timestamp:yyyy-MM-dd HH:mm}";
            LoadReplies();
        }

        private async void LoadReplies()
        {
            RepliesView.ItemsSource = await _db.GetRepliesForThreadAsync(_thread.Id);
        }

        private async void OnSendReplyClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ReplyEditor.Text)) return;

            var reply = new ReplyRecord
            {
                ThreadId = _thread.Id,
                ReplyText = ReplyEditor.Text.Trim(),
                Timestamp = DateTime.Now
            };

            await _db.SaveReplyAsync(reply);
            ReplyEditor.Text = string.Empty;
            LoadReplies();
        }

        private async void OnDeleteReplyClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var reply = button?.CommandParameter as ReplyRecord;

            if (reply == null) return;

            bool confirm = await DisplayAlert("Törlés", "Biztosan törlöd ezt a választ?", "Igen", "Mégse");
            if (!confirm) return;

            await _db.DeleteReplyAsync(reply);
            LoadReplies();
        }

        private async void OnDeleteThreadClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Törlés megerősítése",
                $"Biztosan törlöd a(z) '{_thread.Title}' threadet és az összes hozzászólást?",
                "Igen", "Mégse");

            if (!confirm) return;

            await _db.DeleteThreadWithRepliesAsync(_thread);

            await DisplayAlert("Törölve", "A thread és a válaszok törölve lettek.", "OK");

            await Navigation.PopAsync();
        }
    }
}