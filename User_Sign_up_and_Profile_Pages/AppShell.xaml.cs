namespace User_Sign_up_and_Profile_Pages;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
    }
}