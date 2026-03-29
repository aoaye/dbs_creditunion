using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Text.RegularExpressions;
using System.Configuration;
using DBS_CreditUnion_BIZ;

namespace OOP_CA2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class LodgeWithdraw : Window
    {
        public Account account;
        BalanceAction balanceAction;
        public decimal updatedInitialBalance;

        public LodgeWithdraw(Account _account, BalanceAction _balanceAction)
        {
            InitializeComponent();

            account = _account;
            balanceAction = _balanceAction;
            updatedInitialBalance = account.InitialBalance;
            if (balanceAction == BalanceAction.Lodgement)
            {
                lblLodgeWithdraw.Content = "Lodgement Amount:";
                btnBalanceAction.Content = "Lodge";
            }
            else if (balanceAction == BalanceAction.Withdrawal)
            {
                lblLodgeWithdraw.Content = "Withdrawal Amount:";
                btnBalanceAction.Content = "Withdraw";
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void btnBalanceAction_Click(object sender, RoutedEventArgs e)
        {
            if (balanceAction == BalanceAction.Lodgement)
            {
                updatedInitialBalance = account.InitialBalance + decimal.Parse(txtAmount.Text);

                AccountHandler accountHandler = new AccountHandler();
                accountHandler.UpdateInitialBalance(account, updatedInitialBalance);
                account.InitialBalance = updatedInitialBalance;
                MessageBox.Show("Balance Updated");
                this.Close();
            }

            else if (balanceAction == BalanceAction.Withdrawal)
            {
                decimal withdrawAmount = decimal.Parse(txtAmount.Text);

                if (account.AccountType == AccountType.Current && account.InitialBalance + account.OverdraftLimit < withdrawAmount)
                {
                    MessageBox.Show("You don't have enough Balance and Overdraft.");
                }
                else if (account.AccountType == AccountType.Savings && account.InitialBalance < withdrawAmount)
                {
                    MessageBox.Show("You don't have enough Balance.");
                }

                else
                {
                    updatedInitialBalance = account.InitialBalance - withdrawAmount;

                    AccountHandler accountHandler = new AccountHandler();
                    accountHandler.UpdateInitialBalance(account, updatedInitialBalance);
                    account.InitialBalance = updatedInitialBalance;

                    // Create Audit.
                    TransferAudit transferAudit = new TransferAudit();
                    transferAudit.SenderAccountNumber = account.AccountNumber;
                    transferAudit.DestSortCode = account.SortCode;
                    transferAudit.DestAccountNumber = account.AccountNumber;
                    if (balanceAction == BalanceAction.Lodgement)
                        transferAudit.TransferAmount = decimal.Parse(txtAmount.Text);
                    else if (balanceAction == BalanceAction.Withdrawal)
                        transferAudit.TransferAmount = - decimal.Parse(txtAmount.Text);
                    transferAudit.ReferenceNumber = Guid.NewGuid().ToString();
                    new TransferAuditHandler().Add(transferAudit);

                    MessageBox.Show("Balance Updated");
                    this.Close();
                }

            }

        }

        public void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

    }
}
