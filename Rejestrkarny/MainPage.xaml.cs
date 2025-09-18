namespace Rejestrkarny
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            string adress = email.Text;
            string password1 = haslo1.Text;
            string password2 = haslo2.Text;
            if (adress.Contains("@") && adress.Contains("."))
            {
                if (password1.Length >= 8 && password1.Any(char.IsUpper) && password1.Any(char.IsLower) && password1.Any(char.IsDigit) && password1 == password2)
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
        
        private void OnHaslo(object? sender, EventArgs e)
        {

        }
    }
}
