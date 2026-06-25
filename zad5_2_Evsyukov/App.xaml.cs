using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using zad5_2_Evsyukov.Services;
using zad5_2_Evsyukov.Views;

namespace zad5_2_Evsyukov
{
    public partial class App : Application
    {

        public App()
        {
            InitializeComponent();

            DependencyService.Register<MockDataStore>();
            MainPage = new NavigationPage(new WelcomePage());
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
