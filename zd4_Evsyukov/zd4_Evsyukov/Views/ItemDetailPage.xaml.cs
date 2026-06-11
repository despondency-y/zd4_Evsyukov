using System.ComponentModel;

using Xamarin.Forms;

using zd4_Evsyukov.ViewModels;

namespace zd4_Evsyukov.Views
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