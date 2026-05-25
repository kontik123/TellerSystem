using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Shared;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TellerApp.Services;

namespace TellerApp;

public sealed partial class MainWindow : Window
{
    private readonly ApiClient _api = new();
    private Teller? _teller;

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Login_Click(object sender, RoutedEventArgs e)
    {
        LoginErrorText.Text = "";
        try
        {
            _teller = await _api.Login(TellerNameBox.Text.Trim(), PasswordBox.Password);
            WelcomeText.Text = $"Welcome, {_teller.Name}";
            LoginView.Visibility = Visibility.Collapsed;
            AppView.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            LoginErrorText.Text = ex.Message;
        }
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        _teller = null;
        AppView.Visibility = Visibility.Collapsed;
        LoginView.Visibility = Visibility.Visible;
        PasswordBox.Password = "";
    }

    private void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is not NavigationViewItem item) return;
        var tag = item.Tag?.ToString();
        CallPage.Visibility = tag == "call" ? Visibility.Visible : Visibility.Collapsed;
        CustomerPage.Visibility = tag == "customer" ? Visibility.Visible : Visibility.Collapsed;
        TransactionPage.Visibility = tag == "tx" ? Visibility.Visible : Visibility.Collapsed;
        RatesPage.Visibility = tag == "rates" ? Visibility.Visible : Visibility.Collapsed;
    }

    private async void CallNext_Click(object sender, RoutedEventArgs e)
    {
        if (_teller == null) return;
        await Run(CallResultText, async () =>
        {
            var res = await _api.CallNext((int)DisplayIdBox.Value, _teller.Id);
            return $"Called customer #{res.CustomerNumber} to display {res.DisplayId} from teller {res.TellerId}.";
        });
    }

    private async void AddCustomer_Click(object sender, RoutedEventArgs e)
    {
        await Run(CustomerResultText, async () =>
        {
            var c = await _api.AddCustomer(CustomerNameBox.Text.Trim(), RegistNumberBox.Text.Trim());
            AccountCustomerIdBox.Value = c.Id;
            return $"Created customer: ID {c.Id}, {c.Name}, register {c.RegistNumber}.";
        });
    }

    private async void AddAccount_Click(object sender, RoutedEventArgs e)
    {
        await Run(AccountResultText, async () =>
        {
            var type = ((ComboBoxItem)AccountTypeBox.SelectedItem).Content.ToString() ?? "Saving";
            await _api.AddAccount((int)AccountCustomerIdBox.Value, type);
            return "Account created.";
        });
    }

    private async void Deposit_Click(object sender, RoutedEventArgs e)
    {
        await Run(TxResultText, async () =>
        {
            var r = await _api.Deposit((int)TxCustomerIdBox.Value, TxAccountBox.Text.Trim(), TxAmountBox.Value);
            return $"Deposit OK. {r.AccountNumber}: {r.OldBalance:0.00} → {r.NewBalance:0.00}";
        });
    }

    private async void Withdraw_Click(object sender, RoutedEventArgs e)
    {
        await Run(TxResultText, async () =>
        {
            var r = await _api.Withdraw((int)TxCustomerIdBox.Value, TxAccountBox.Text.Trim(), TxAmountBox.Value);
            return $"Withdraw OK. {r.AccountNumber}: {r.OldBalance:0.00} → {r.NewBalance:0.00}";
        });
    }

    private async void Transfer_Click(object sender, RoutedEventArgs e)
    {
        await Run(TransferResultText, async () =>
        {
            var r = await _api.Transfer(
                (int)TxCustomerIdBox.Value,
                TransferFromAccountBox.Text.Trim(),
                TransferTargetBox.Text.Trim(),
                TransferAmountBox.Value
            );

            return
                $"Transferred {TransferAmountBox.Value:0.00} successfully.\n\n" +
                $"From {r.FromAccount}: " +
                $"{r.OldFromBalance:0.00} → {r.NewFromBalance:0.00}\n\n" +
                $"To {r.ToAccount}: " +
                $"{r.OldToBalance:0.00} → {r.NewToBalance:0.00}";
        });
    }

    private static async Task Run(TextBlock output, Func<Task<string>> action)
    {
        output.Foreground = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Black);
        output.Text = "Working...";
        try
        {
            output.Text = await action();
        }
        catch (Exception ex)
        {
            output.Foreground = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Crimson);
            output.Text = ex.Message;
        }
    }

    private readonly ObservableCollection<CurrencyRateEditItem> _rates = new();

    private async void LoadRates_Click(object sender, RoutedEventArgs e)
    {
        await LoadRates();
    }

    private async Task LoadRates()
    {
        RateResultText.Text = "Loading rates...";

        try
        {
            var rates = await _api.GetCurrencyRates();

            _rates.Clear();

            foreach (var rate in rates)
            {
                _rates.Add(new CurrencyRateEditItem
                {
                    Code = rate.Code,
                    Name = CurrencyName(rate.Code),
                    Rate = rate.Rate,
                    OriginalRate = rate.Rate
                });
            }

            RatesList.ItemsSource = _rates;
            RateResultText.Text = $"Loaded {_rates.Count} rates.";
        }
        catch (Exception ex)
        {
            RateResultText.Text = ex.Message;
        }
    }

    private async void SaveChangedRates_Click(object sender, RoutedEventArgs e)
    {
        var changed = _rates
            .Where(r => r.IsChanged)
            .ToList();

        if (changed.Count == 0)
        {
            RateResultText.Text = "No changed rates.";
            return;
        }

        try
        {
            foreach (var rate in changed)
            {
                await _api.UpdateCurrencyRate(rate.Code, rate.Rate);
                rate.OriginalRate = rate.Rate;
            }

            RateResultText.Text = $"Updated {changed.Count} changed rate(s).";
        }
        catch (Exception ex)
        {
            RateResultText.Text = ex.Message;
        }
    }

    private string CurrencyName(string code)
    {
        return code.ToUpper() switch
        {
            "USD" => "АМЕРИК ДОЛЛАР",
            "EUR" => "EВРО",
            "JPY" => "ЯПОНЫ ИЕН",
            "CHF" => "ШВЕЙЦАР ФРАНК",
            "GBP" => "АНГЛИЙН ФУНТ",
            "HKD" => "ГОНКОНГ ДОЛЛАР",
            "CNY" => "ХЯТАДЫН ЮАНЬ",
            "KRW" => "БНСУ-ЫН ВОН",
            "CAD" => "КАНАД ДОЛЛАР",
            "AUD" => "АВСТРАЛИ ДОЛЛАР",
            "SGD" => "СИНГАПУР ДОЛЛАР",
            "NZD" => "ШИНЭ ЗЕЛАНД ДОЛЛАР",
            _ => code
        };
    }
}
