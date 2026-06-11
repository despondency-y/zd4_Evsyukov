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
            DependencyService.Register<MockDataStore>();

            var tabbedPage = new TabbedPage();

            Xamarin.Forms.PlatformConfiguration.AndroidSpecific.TabbedPage.SetToolbarPlacement(
                tabbedPage,
                Xamarin.Forms.PlatformConfiguration.AndroidSpecific.ToolbarPlacement.Top
            );
            tabbedPage.Children.Add(new CalculatorPage { Title = "Калькулятор" });
            tabbedPage.Children.Add(new CurrencyPage { Title = "Курсы валют" });

            MainPage = tabbedPage;
            //DependencyService.Register<MockDataStore>();
            //MainPage = new CalculatorPage();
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
