using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using zd4_Evsyukov.Services;
using zd4_Evsyukov.Views;

namespace zd4_Evsyukov
{
    public partial class App : Application
    {

        public App()
        {
            InitializeComponent();
            // Используем NavigationPage для навигации
            // Начинаем со страницы LoginPage
            MainPage = new NavigationPage(new zd4_Evsyukov.Views.LoginPage());
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
