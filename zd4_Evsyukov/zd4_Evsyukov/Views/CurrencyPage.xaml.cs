using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace zd4_Evsyukov.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CurrencyPage : ContentPage
    {
        public CurrencyPage()
        {
            InitializeComponent();
            CurrencyDatePicker.Date = new DateTime(2023, 5, 29);
        }

        private void OnDateSelected(object sender, DateChangedEventArgs e)
        {
            if (UsdLabel == null || EurLabel == null) return;

            if (e.NewDate.Day % 2 == 0)
            {
                UsdLabel.Text = "USD  81.250";
                EurLabel.Text = "EUR  87.400";
            }
            else
            {
                UsdLabel.Text = "USD  80.000";
                EurLabel.Text = "EUR  86.000";
            }
        }
    }
}