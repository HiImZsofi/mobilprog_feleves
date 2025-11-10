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
    }
}