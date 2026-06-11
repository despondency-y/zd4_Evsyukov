using System;
using System.Collections.Generic;

using Xamarin.Forms;

using zd4_Evsyukov.ViewModels;
using zd4_Evsyukov.Views;

namespace zd4_Evsyukov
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
