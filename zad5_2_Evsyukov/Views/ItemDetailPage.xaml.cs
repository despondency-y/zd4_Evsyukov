using System.ComponentModel;

using Xamarin.Forms;

using zad5_2_Evsyukov.ViewModels;

namespace zad5_2_Evsyukov.Views
{
    public partial class ItemDetailPage : ContentPage
    {
        public ItemDetailPage()
        {
            InitializeComponent();
            BindingContext = new ItemDetailViewModel();
        }
    }
}