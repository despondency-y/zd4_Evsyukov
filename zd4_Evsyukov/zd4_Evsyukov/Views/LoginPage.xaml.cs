using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using zd4_Evsyukov.ViewModels;

namespace zd4_Evsyukov.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
            headerLabel.StyleId = "headerLabel";
            welcomeLayout.StyleId = "welcomeLayout";
        }

        private async void SignInButton_Clicked(object sender, EventArgs e)
        {
            //очищаем ошибки
            LastNameError.IsVisible = false;
            FirstNameError.IsVisible = false;

            bool hasError = false;

            // проверяем фамилии
            if (string.IsNullOrWhiteSpace(LastNameEntry.Text))
            {
                LastNameError.Text = "Введите фамилию!";
                LastNameError.IsVisible = true;
                hasError = true;
            }
            else if (LastNameEntry.Text.Length < 2)
            {
                LastNameError.Text = "Фамилия должна содержать минимум 2 символа";
                LastNameError.IsVisible = true;
                hasError = true;
            }

            // проверяем имена
            if (string.IsNullOrWhiteSpace(FirstNameEntry.Text))
            {
                FirstNameError.Text = "Введите имя!";
                FirstNameError.IsVisible = true;
                hasError = true;
            }
            else if (FirstNameEntry.Text.Length < 2)
            {
                FirstNameError.Text = "Имя должно содержать минимум 2 символа";
                FirstNameError.IsVisible = true;
                hasError = true;
            }

            if (hasError) return;

            // переход на калькулятор с передачей фамилии
            var lastName = LastNameEntry.Text.Trim();
            var firstName = FirstNameEntry.Text.Trim();

            // создаём NavigationPage и переходим
            var calculatorPage = new CalculatorPage(lastName, firstName);
            await Navigation.PushAsync(new CalculatorPage(lastName,firstName));
        }
    }
}