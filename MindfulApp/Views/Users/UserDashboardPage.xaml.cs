using MindfulApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MindfulApp.Views.Users
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class UserDashboardPage : ContentPage
    {
        public UserDashboardPage()
        {
            InitializeComponent();

            // Set welcome message dynamically
            string userName = SessionManager.LoggedInUser?.FullName ?? "User";
            WelcomeLabel.Text = $"Welcome, {userName}!";
        }


        private async void OnMeditationTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MeditationPage());
        }

    }
}