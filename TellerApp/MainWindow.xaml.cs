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
    private CustomerInfoResponse? _customerPageCustomer;
    private CustomerInfoResponse? _sourceCustomer;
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
            string name = RequireText(CustomerNameBox.Text, "Customer name is required.");
            string registNumber = RequireText(RegistNumberBox.Text, "Register number is required.");

            var c = await _api.AddCustomer(name, registNumber);
            AccountCustomerIdBox.Value = c.Id;
            CustomerLookupRegisterBox.Text = c.RegistNumber;
            await LoadCustomerDetails(c.RegistNumber);

            return $"Created customer: ID {c.Id}, {c.Name}, register {c.RegistNumber}.";
        });
    }

    private async void AddAccount_Click(object sender, RoutedEventArgs e)
    {
        await Run(AccountResultText, async () =>
        {
            var type = ((ComboBoxItem)AccountTypeBox.SelectedItem).Content.ToString() ?? "Saving";
            int customerId = _customerPageCustomer?.Id ?? RequirePositiveId(AccountCustomerIdBox.Value);

            await _api.AddAccount(customerId, type);

            if (_customerPageCustomer != null)
                await LoadCustomerDetails(_customerPageCustomer.RegistNumber);

            return $"Account created for customer ID {customerId}.";
        });
    }

    private async void FindCustomer_Click(object sender, RoutedEventArgs e)
    {
        await Run(CustomerLookupResultText, async () =>
        {
            await LoadCustomerDetails(CustomerLookupRegisterBox.Text.Trim());
            return "Customer loaded.";
        });
    }

    private async Task LoadCustomerDetails(string registNumber)
    {
        _customerPageCustomer = await _api.GetCustomer(
            RequireText(registNumber, "Register number is required.")
        );

        AccountCustomerIdBox.Value = _customerPageCustomer.Id;
        CustomerDetailsText.Text = FormatCustomer(_customerPageCustomer);
        CustomerAccountsList.ItemsSource = _customerPageCustomer.Accounts;
    }

    private async void LoadSourceCustomer_Click(object sender, RoutedEventArgs e)
    {
        await Run(TxResultText, async () =>
        {
            _sourceCustomer = await _api.GetCustomer(
                RequireText(TxRegisterBox.Text, "Source register number is required.")
            );

            SourceCustomerText.Text = FormatCustomer(_sourceCustomer);
            FillAccountCombo(SourceAccountBox, _sourceCustomer.Accounts);

            return "Source customer loaded.";
        });
    }

    private async void Deposit_Click(object sender, RoutedEventArgs e)
    {
        await Run(TxResultText, async () =>
        {
            var customer = RequireCustomer(_sourceCustomer, "Load a source customer first.");
            var account = RequireSelectedAccount(SourceAccountBox, "Choose a source account.");
            var amount = RequirePositiveAmount(TxAmountBox.Value);

            var r = await _api.Deposit(customer.Id, account.AccountNumber, amount);
            await RefreshSourceCustomer();

            return
                $"Deposit complete.\n" +
                $"{customer.Name} | {r.AccountNumber}: {r.OldBalance:0.00} → {r.NewBalance:0.00}";
        });
    }

    private async void Withdraw_Click(object sender, RoutedEventArgs e)
    {
        await Run(TxResultText, async () =>
        {
            var customer = RequireCustomer(_sourceCustomer, "Load a source customer first.");
            var account = RequireSelectedAccount(SourceAccountBox, "Choose a source account.");
            var amount = RequirePositiveAmount(TxAmountBox.Value);

            var r = await _api.Withdraw(customer.Id, account.AccountNumber, amount);
            await RefreshSourceCustomer();

            return
                $"Withdraw complete.\n" +
                $"{customer.Name} | {r.AccountNumber}: {r.OldBalance:0.00} → {r.NewBalance:0.00}";
        });
    }

    private async void Transfer_Click(object sender, RoutedEventArgs e)
    {
        await Run(TransferResultText, async () =>
        {
            var sourceCustomer = RequireCustomer(_sourceCustomer, "Load a source customer first.");
            var sourceAccount = RequireSelectedAccount(SourceAccountBox, "Choose a source account.");
            var targetAccountNumber = RequireText(
                TargetAccountNumberBox.Text,
                "Target account number is required."
            );
            var amount = RequirePositiveAmount(TransferAmountBox.Value);

            if (sourceAccount.AccountNumber == targetAccountNumber)
                throw new InvalidOperationException("Source and target accounts must be different.");

            var r = await _api.Transfer(
                sourceCustomer.Id,
                sourceAccount.AccountNumber,
                targetAccountNumber,
                amount
            );

            await RefreshSourceCustomer();

            return
                $"Transferred {amount:0.00} successfully.\n\n" +
                $"From: {sourceCustomer.Name} | {r.FromAccount}\n" +
                $"{r.OldFromBalance:0.00} → {r.NewFromBalance:0.00}\n\n" +
                $"To account: {r.ToAccount}\n" +
                $"{r.OldToBalance:0.00} → {r.NewToBalance:0.00}";
        });
    }

    private async Task RefreshSourceCustomer()
    {
        if (_sourceCustomer == null)
            return;

        string selectedAccount = GetSelectedAccountNumber(SourceAccountBox);

        _sourceCustomer = await _api.GetCustomer(_sourceCustomer.RegistNumber);
        SourceCustomerText.Text = FormatCustomer(_sourceCustomer);
        FillAccountCombo(SourceAccountBox, _sourceCustomer.Accounts, selectedAccount);
    }

    private static CustomerInfoResponse RequireCustomer(
        CustomerInfoResponse? customer,
        string message)
    {
        return customer ?? throw new InvalidOperationException(message);
    }

    private static Account RequireSelectedAccount(ComboBox combo, string message)
    {
        return combo.SelectedItem is AccountChoice choice
            ? choice.Account
            : throw new InvalidOperationException(message);
    }

    private static double RequirePositiveAmount(double amount)
    {
        if (double.IsNaN(amount) || amount <= 0)
            throw new InvalidOperationException("Amount must be greater than 0.");

        return amount;
    }

    private static int RequirePositiveId(double value)
    {
        if (double.IsNaN(value) || value <= 0)
            throw new InvalidOperationException("Customer ID must be greater than 0.");

        return (int)value;
    }

    private static string RequireText(string value, string message)
    {
        value = value.Trim();

        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException(message);

        return value;
    }

    private static string GetSelectedAccountNumber(ComboBox combo)
    {
        return combo.SelectedItem is AccountChoice choice
            ? choice.Account.AccountNumber
            : "";
    }

    private static void FillAccountCombo(
        ComboBox combo,
        System.Collections.Generic.IReadOnlyList<Account> accounts,
        string selectedAccountNumber = "")
    {
        combo.Items.Clear();

        foreach (var account in accounts)
            combo.Items.Add(new AccountChoice(account));

        if (combo.Items.Count == 0)
        {
            combo.SelectedIndex = -1;
            return;
        }

        int selectedIndex = 0;

        if (!string.IsNullOrWhiteSpace(selectedAccountNumber))
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (combo.Items[i] is AccountChoice choice &&
                    choice.Account.AccountNumber == selectedAccountNumber)
                {
                    selectedIndex = i;
                    break;
                }
            }
        }

        combo.SelectedIndex = selectedIndex;
    }

    private static string FormatCustomer(CustomerInfoResponse customer)
    {
        return
            $"{customer.Name} | ID {customer.Id} | Register {customer.RegistNumber} | " +
            $"Accounts {customer.Accounts.Count}";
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

    private sealed class AccountChoice
    {
        public AccountChoice(Account account)
        {
            Account = account;
        }

        public Account Account { get; }

        public override string ToString()
        {
            return
                $"{Account.AccountNumber} | {Account.AccountType} | " +
                $"Balance {Account.Balance:0.00}";
        }
    }
}
