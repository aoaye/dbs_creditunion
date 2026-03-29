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
    public partial class frmTransfer : Window
    {
        public Account account;
        public decimal updatedInitialBalance;

        public frmTransfer(Account _account)
        {
            InitializeComponent();
            account = _account;
            List<Account> dbsAccounts = new AccountHandler().GetShowList();
            dbsAccounts.Remove(dbsAccounts.Find(x => x.AccountNumber == account.AccountNumber));
            cbxAccNumber.ItemsSource = dbsAccounts;
            cbxAccNumber.SelectedIndex = 0;

            txtRefNumber.Text = Guid.NewGuid().ToString();
            txtRefNumber.IsEnabled = false;

            if (account.AccountType == AccountType.Current)
            {
                txtDestAccountNumber.Visibility = Visibility.Visible;
                cbxAccNumber.Visibility = Visibility.Hidden;
            }
            else if (account.AccountType == AccountType.Savings)
            {
                txtDestSortCode.Text = ConfigurationManager.AppSettings["SortCode"].ToString();
                txtDestSortCode.IsEnabled = false;

                txtDestAccountNumber.Visibility = Visibility.Hidden;
                cbxAccNumber.Visibility = Visibility.Visible;
                Thickness margin = cbxAccNumber.Margin;
                margin.Top = 40;
                margin.Left = 160;
                cbxAccNumber.Margin = margin;
            }
        }
        public void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void btnSend_Click(object sender, RoutedEventArgs e)
        {
            decimal sentAmount = decimal.Parse(txtTransferAmount.Text);

            if (account.AccountType == AccountType.Current && account.InitialBalance + account.OverdraftLimit < sentAmount)
            {
                MessageBox.Show("You don't have enough Balance and Overdraft.");
            }
            else if (account.AccountType == AccountType.Savings && account.InitialBalance < sentAmount)
            {
                MessageBox.Show("You don't have enough Balance.");
            }
            else
            {
                AccountHandler accountHandler = new AccountHandler();
                if (account.AccountType == AccountType.Current)
                {
                    // Update balance.
                    updatedInitialBalance = account.InitialBalance - sentAmount;
                    accountHandler.UpdateInitialBalance(account, updatedInitialBalance);
                    account.InitialBalance = updatedInitialBalance;
                    MessageBox.Show("Balance Updated");

                    // Create  Audit.
                    TransferAudit transferAudit = new TransferAudit();
                    transferAudit.SenderAccountNumber = account.AccountNumber;
                    transferAudit.DestSortCode = txtDestSortCode.Text;
                    transferAudit.DestAccountNumber = txtDestAccountNumber.Text;
                    transferAudit.TransferAmount = -decimal.Parse(txtTransferAmount.Text);
                    transferAudit.ReferenceNumber = txtRefNumber.Text;
                    new TransferAuditHandler().Add(transferAudit);

                    this.Close();
                }
                else if (account.AccountType == AccountType.Savings)
                {
                    // Update Receiver's balance.
                    Account receiverAccount = accountHandler.GetByAccountNumber(cbxAccNumber.SelectedValue.ToString());
                    accountHandler.LodgeMoney(receiverAccount, sentAmount);

                    // Create Receiver Audit.
                    TransferAudit receiverTransferAudit = new TransferAudit();
                    receiverTransferAudit.SenderAccountNumber = receiverAccount.AccountNumber;
                    receiverTransferAudit.DestSortCode = txtDestSortCode.Text;
                    receiverTransferAudit.DestAccountNumber = receiverAccount.AccountNumber;
                    receiverTransferAudit.TransferAmount = decimal.Parse(txtTransferAmount.Text);
                    receiverTransferAudit.ReferenceNumber = txtRefNumber.Text;
                    new TransferAuditHandler().Add(receiverTransferAudit);

                    // Update sender's balance.
                    updatedInitialBalance = account.InitialBalance - sentAmount;
                    accountHandler.UpdateInitialBalance(account, updatedInitialBalance);
                    account.InitialBalance = updatedInitialBalance;
                    MessageBox.Show("Balance Updated");

                    // Create Sender Audit.
                    TransferAudit senderTransferAudit = new TransferAudit();
                    senderTransferAudit.SenderAccountNumber = account.AccountNumber;
                    senderTransferAudit.DestSortCode = txtDestSortCode.Text;
                    senderTransferAudit.DestAccountNumber = cbxAccNumber.SelectedValue.ToString();
                    senderTransferAudit.TransferAmount = -decimal.Parse(txtTransferAmount.Text);
                    senderTransferAudit.ReferenceNumber = txtRefNumber.Text;
                    new TransferAuditHandler().Add(senderTransferAudit);

                    this.Close();
                }
            }
        }
    }
}
