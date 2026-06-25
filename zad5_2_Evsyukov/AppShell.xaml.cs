using System;
using System.Collections.Generic;

using Xamarin.Forms;

using zad5_2_Evsyukov.ViewModels;
using zad5_2_Evsyukov.Views;

namespace zad5_2_Evsyukov
{
    public partial class AppShell : Xamarin.Forms.Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ItemDetailPage), typeof(ItemDetailPage));
            Routing.RegisterRoute(nameof(NewItemPage), typeof(NewItemPage));
        }

    }
}
