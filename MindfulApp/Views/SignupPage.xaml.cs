using MindfulApp.Models;
using MindfulApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MindfulApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SignupPage : ContentPage
    {
        private readonly UserService _userService;

        public SignupPage()
        {
            InitializeComponent();
            _userService = new UserService(); // Use the service we made earlier
        }

        private async void OnCreateAccountClicked(object sender, EventArgs e)
        {
            string fullName = FullNameEntry.Text?.Trim();
            string email = EmailEntry.Text?.Trim();
            string password = PasswordEntry.Text;
            string confirmPassword = ConfirmPasswordEntry.Text;

            // Validate required fields
            if (string.IsNullOrEmpty(fullName))
            {
                await DisplayAlert("Validation Error", "Full Name is required.", "OK");
                return;
            }

            if (string.IsNullOrEmpty(email))
            {
                await DisplayAlert("Validation Error", "Email is required.", "OK");
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                await DisplayAlert("Validation Error", "Password is required.", "OK");
                return;
            }

            if (password != confirmPassword)
            {
                await DisplayAlert("Validation Error", "Passwords do not match.", "OK");
                return;
            }

            if (!TermsCheckBox.IsChecked)
            {
                await DisplayAlert("Error", "You must agree to the Terms and Privacy Policy.", "OK");
                return;
            }

            // Create User object
            var newUser = new User
            {
                FullName = fullName,
                Email = email,
                
                Password = password,
                CreatedDate = DateTime.Now
            };

            bool isCreated = await _userService.CreateUserAsync(newUser);

            if (isCreated)
            {
                await DisplayAlert("Success", "Account created successfully!", "OK");
                // Optionally navigate to login page
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Error", "Failed to create account. Try again.", "OK");
            }
        }
    }
}