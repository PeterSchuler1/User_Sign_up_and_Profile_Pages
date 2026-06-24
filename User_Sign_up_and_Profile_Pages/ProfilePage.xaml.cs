namespace User_Sign_up_and_Profile_Pages;

[QueryProperty(nameof(Username), "Username")]
[QueryProperty(nameof(Email), "Email")]
public partial class ProfilePage : ContentPage
{
    private string username;
    private string email;

    public string Username
    {
        get => username;
        set
        {
            username = Uri.UnescapeDataString(value ?? "");
            UsernameLabel.Text = username;
        }
    }

    public string Email
    {
        get => email;
        set
        {
            email = Uri.UnescapeDataString(value ?? "");
            EmailLabel.Text = email;
        }
    }

    public ProfilePage()
    {
        InitializeComponent();
    }

    private async void OnSignOutClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }
}