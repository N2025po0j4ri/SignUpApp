namespace SignUpApp
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        private void OnSignUpBtnClicked(object sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            // Basic required field validation
            if (string.IsNullOrWhiteSpace(Username.Text) ||
                string.IsNullOrWhiteSpace(UserEmail.Text) ||
                string.IsNullOrWhiteSpace(Password.Text) ||
                string.IsNullOrWhiteSpace(ConfirmPassword.Text))
            {
                ShowError("All fields are required.");
                return;
            }

            // Password match validation
            if (Password.Text != ConfirmPassword.Text)
            {
                ShowError("Passwords do not match.");
                return;
            }

            // If valid, navigate with parameters

            var myData = new Dictionary<string, object>
            {
                {"username",$"{Username.Text}" },
                {"useremail", $"{UserEmail.Text}" }
            };
            //  Shell.Current.GoToAsync($"{nameof(HomePage)}?username={Username.Text}&age={Age.Text}");
            Shell.Current.GoToAsync(nameof(HomePage), myData);
        }

        private void ShowError(string message)
        {
            ErrorLabel.Text = message;
            ErrorLabel.IsVisible = true;
        }

    }
}

