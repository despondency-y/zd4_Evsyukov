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
    public partial class CalculatorPage : ContentPage
    {
        private string _userLastName;
        private string _userFirstName;
        public CalculatorPage()
        {

            InitializeComponent();
            if (ProcentSlider != null)
            {             
                ProcentSlider.Maximum = 30;
                ProcentSlider.Value = 5;
                ProcentSlider.Minimum = 1;
            }
            if (PaymentTypePicker != null)
            {
                PaymentTypePicker.SelectedIndex = 0;
            }
        }

        // конструктор с передачей данных пользователя
        public CalculatorPage(string lastName, string firstName)
        {
            InitializeComponent();
            _userLastName = lastName;
            _userFirstName = firstName;

            //приветствие
            WelcomeLabel.Text = $"Здравствуйте, {lastName} {firstName}!";
        }


        private void CalculateLoan()
        {
            if (AmountEntry == null || PeriodEntry == null || ProcentSlider == null ||
                PaymentTypePicker == null || MonthlyPaymentLabel == null ||
                TotalSumLabel == null || OverpaymentLabel == null) return;

            if (!double.TryParse(AmountEntry.Text, out double creditAmount) ||
                !int.TryParse(PeriodEntry.Text, out int months) || months <= 0)
            {
                MonthlyPaymentLabel.Text = "Ежемесячный платеж: ....";
                TotalSumLabel.Text = "Общая сумма: ....";
                OverpaymentLabel.Text = "Переплата: ....";
                return;
            }

            double annualRate = ProcentSlider.Value;
            double monthlyRate = annualRate / 12 / 100;

            if (PaymentTypePicker.SelectedItem?.ToString() == "Аннуитетный")
            {
                double monthlyPayment = creditAmount * (monthlyRate * Math.Pow(1 + monthlyRate, months)) / (Math.Pow(1 + monthlyRate, months) - 1);
                double totalSum = monthlyPayment * months;
                double overpayment = totalSum - creditAmount;

                MonthlyPaymentLabel.Text = $"Ежемесячный платеж: {monthlyPayment:F2}";
                TotalSumLabel.Text = $"Общая сумма: {totalSum:F2}";
                OverpaymentLabel.Text = $"Переплата: {overpayment:F2}";
            }
            else
            {
                double principalPayment = creditAmount / months;
                double totalSum = 0;
                double remainingAmount = creditAmount;

                for (int i = 0; i < months; i++)
                {
                    double interestPayment = remainingAmount * monthlyRate;
                    totalSum += principalPayment + interestPayment;
                    remainingAmount -= principalPayment;
                }

                double overpayment = totalSum - creditAmount;

                TotalSumLabel.Text = $"Общая сумма: {totalSum:F2}";
                OverpaymentLabel.Text = $"Переплата: {overpayment:F2}";
            }
        }

        private void AmountEntry_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalculateLoan();
        }

        private void PeriodEntry_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalculateLoan();
        }

        private void PaymentTypePicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (MonthlyPaymentLabel == null || PaymentTypePicker == null) return;

            if (PaymentTypePicker.SelectedItem?.ToString() == "Аннуитетный")
            {
                MonthlyPaymentLabel.IsVisible = true;
            }
            else
            {
                MonthlyPaymentLabel.IsVisible = false;
            }
            CalculateLoan();
        }

        private void ProcentSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            if (RateLabel == null) return;
            RateLabel.Text = $"{Math.Round(e.NewValue, 1)}%";
            CalculateLoan();
        }

        private async void CurrencyButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CurrencyPage());
        }
    }
}