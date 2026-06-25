using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace zad5_2_Evsyukov.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MainCarouselPage : CarouselPage
    {
        private string _userName;
        public MainCarouselPage(string userName)
        {
            InitializeComponent();
            _userName = userName;
            GreetingLabel.Text = $"Здравствуйте, {userName}!";
        }

        // === УВЕДОМЛЕНИЯ ===
        private void UpdateNotification(string message)
        {
            NotificationLabel.Text = $"[{DateTime.Now:HH:mm:ss}] {message}";
            NotificationLabel.TextColor = Color.FromHex("#2E7D32");

            // Анимация
            Device.StartTimer(TimeSpan.FromSeconds(3), () =>
            {
                NotificationLabel.TextColor = Color.FromHex("#333333");
                return false;
            });
        }

        private void CircleSlider_ValueChanged(object sender, ValueChangedEventArgs e) {}

        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            Slider slider = sender as Slider;
            double value = Math.Round(e.NewValue);

            if (slider == SimpleSlider)
                SimpleSliderLabel.Text = value.ToString();
            else if (slider == CircleSlider)
                CircleSliderLabel.Text = value.ToString();
            else if (slider == DotsSlider)
                DotsSliderLabel.Text = value.ToString();

            UpdateNotification($"Слайдер изменён: {value}");
        }

        private void OnRangeSliderChanged(object sender, ValueChangedEventArgs e)
        {
            double low = Math.Round(RangeSliderLow.Value);
            double high = Math.Round(RangeSliderHigh.Value);

            if (low > high)
            {
                if (sender == RangeSliderLow)
                    RangeSliderLow.Value = high;
                else
                    RangeSliderHigh.Value = low;
            }

            RangeSliderLabel.Text = $"{Math.Round(RangeSliderLow.Value)} - {Math.Round(RangeSliderHigh.Value)}";
            UpdateNotification($"Двойной слайдер: {RangeSliderLabel.Text}");
        }

        private void OnToggleClicked(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            bool isOn = btn.Text == "ON";

            btn.Text = isOn ? "OFF" : "ON";

            if (isOn)
            {
                btn.Style = (Style)Application.Current.Resources["toggleBtnOff"];
                UpdateNotification($"Переключатель выключен");
            }
            else
            {
                btn.Style = (Style)Application.Current.Resources["toggleBtnOn"];
                UpdateNotification($"Переключатель включён");
            }
        }

        private void OnRadioChanged(object sender, CheckedChangedEventArgs e)
        {
            if (e.Value)
            {
                RadioButton radio = sender as RadioButton;
                RadioSelectionLabel.Text = $"Выбран: {radio.Content}";
                UpdateNotification($"Выбран радио-вариант: {radio.Content}");
            }
        }

        private void OnCheckChanged(object sender, CheckedChangedEventArgs e)
        {
            List<string> selected = new List<string>();
            if (Check1.IsChecked) selected.Add("Опция A");
            if (Check2.IsChecked) selected.Add("Опция B");

            CheckSelectionLabel.Text = selected.Count > 0 ? $"Выбрано: {string.Join(", ", selected)}" : "Ничего не выбрано";
            UpdateNotification($"Чекбоксы изменены: {CheckSelectionLabel.Text}");
        }

        private void OnActionButtonClicked(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            UpdateNotification($"Нажата кнопка: {btn.Text}");
        }

        private void OnCircleButtonClicked(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            UpdateNotification($"Нажата круглая кнопка #{btn.Text}");
        }

        private void OnDropdownItemSelected(object sender, EventArgs e)
        {
            var button = (Button)sender;
            DropdownBtn.Text = button.Text + "  ∨";
            DropdownContent.IsVisible = false; // Закрываем список после выбора
        }

        private void OnDropdownToggleClicked(object sender, EventArgs e)
        {
            DropdownContent.IsVisible = !DropdownContent.IsVisible;
        }
    }
}