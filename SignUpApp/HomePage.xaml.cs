namespace SignUpApp;
[QueryProperty(nameof(User_Name), "username")]
[QueryProperty(nameof(UserEmail), "useremail")]
public partial class HomePage : ContentPage
{
    public string User_Name { get; set;}
	public string UserEmail { get; set; }
    public HomePage()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Add blank line after the text
        
        LblUsername.Text = $"Username: {User_Name}{Environment.NewLine}";
        LblUserEmail.Text = $"UserEmail: {UserEmail}{Environment.NewLine}";
        MessageLabel.Text = "Confirmation for successful signup!"+ $"{Environment.NewLine}";
    }
    private void Button_Clicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("..");
       // Shell.Current.GoToAsync("../AnotherPage");
    }
}