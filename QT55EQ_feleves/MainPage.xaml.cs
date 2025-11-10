using QT55EQ_feleves.Models;
using QT55EQ_feleves.Services;

namespace QT55EQ_feleves
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnAddThreadClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddThreadPage());
        }

        private async void OnViewThreadsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ThreadsListPage());
        }
    }
}
