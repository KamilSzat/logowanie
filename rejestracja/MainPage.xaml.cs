namespace rejestracja
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Zaloguj_Clicked(object? sender, EventArgs e)
        {
            string adress = EntryEmail.Text;
            string password = EntryHaslo.Text;
            string password1 = EntryHaslo2.Text;
            if (adress.Contains("@") && adress.Contains("."))
            {
                if (password.Length >= 8 && password.Any(char.IsUpper) && password.Any(char.IsLower) && password.Any(char.IsDigit) && password == password1)
                {
                    DisplayAlert("Sukces", "Witaj " + adress + "!", "OK");
                }
                else
                {
                    DisplayAlert("Błąd", "Hasło musi mieć co najmniej 8 znaków, zawierać dużą literę, małą literę, i obydwa hasła mają się zgadzać", "OK");
                }
            }
            else
            {
                DisplayAlert("Błąd", "Niepoprawny adres email.", "OK");
            }

        }
    }
}
