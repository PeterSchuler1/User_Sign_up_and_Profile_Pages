using System.Text.RegularExpressions;

namespace User_Sign_up_and_Profile_Pages;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnSignUpClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        string username = UsernameEntry.Text?.Trim();
        string email = EmailEntry.Text?.Trim();
        string password = PasswordEntry.Text;
        string confirmPassword = ConfirmPasswordEntry.Text;

        // Required field validation
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(confirmPassword))
        {
            ErrorLabel.Text = "All fields are required.";
            ErrorLabel.IsVisible = true;
            return;
        }

        // Email validation
        string emailPattern =
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        if (!Regex.IsMatch(email, emailPattern))
        {
            ErrorLabel.Text = "Please enter a valid email address.";
            ErrorLabel.IsVisible = true;
            return;
        }

        // Password validation
        if (password != confirmPassword)
        {
            ErrorLabel.Text = "Passwords do not match.";
            ErrorLabel.IsVisible = true;
            return;
        }

        // Navigate to profile page using URI and query parameters
        await Shell.Current.GoToAsync(
            $"{nameof(ProfilePage)}?Username={Uri.EscapeDataString(username)}&Email={Uri.EscapeDataString(email)}");
    }
}
