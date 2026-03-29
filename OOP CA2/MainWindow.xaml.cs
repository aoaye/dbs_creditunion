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
    public partial class MainWindow : Window
    {
        public List<County> lstCounty;
        public Account account;
        DBSUser dbsUser;

        public MainWindow(DBSUser _dbsUser)
        {
            InitializeComponent();

            dbsUser = _dbsUser;
            grdAccountList.ItemsSource = new AccountHandler().GetShowList();
            lstCounty = new CountyHandler().GetList();
            txtSortCode.Text = ConfigurationManager.AppSettings["SortCode"].ToString();

            cbxCounty.ItemsSource = lstCounty;
            grpAccountForm.Visibility = Visibility.Hidden;
        }

        private void mnuMainAccEditAccount_Click(object sender, RoutedEventArgs e)
        {
            grpAccountForm.Visibility = Visibility.Hidden;
            lblMessage.Visibility = Visibility.Visible;
            lblMessage.Content = "Select Account from left menu to edit.";
        }

        private void mnuMainAccDepositFunds_Click(object sender, RoutedEventArgs e)
        {
            grpAccountForm.Visibility = Visibility.Hidden;
            lblMessage.Visibility = Visibility.Visible;
            if (grdAccountList.SelectedItem == null)
                lblMessage.Content = "Select Account from left menu to Deposit.";
            else
            {
                string accountNumber = ((Account)grdAccountList.SelectedItem).AccountNumber;
                account = new AccountHandler().GetByAccountNumber(accountNumber);
                LodgeFund_Click(sender, e);
            }
        }

        private void mnuMainAccWithdrawFunds_Click(object sender, RoutedEventArgs e)
        {
            grpAccountForm.Visibility = Visibility.Hidden;
            lblMessage.Visibility = Visibility.Visible;
            if (grdAccountList.SelectedItem == null)
                lblMessage.Content = "Select Account from left menu to Withdraw.";
            else
            {
                string accountNumber = ((Account)grdAccountList.SelectedItem).AccountNumber;
                account = new AccountHandler().GetByAccountNumber(accountNumber);
                WithdrawFund_Click(sender, e);
            }
        }
        

        private void mnuMainAccNewAccount_Click(object sender, RoutedEventArgs e)
        {
            account = null;
            lblMessage.Visibility = Visibility.Hidden;
            grpAccountForm.Visibility = Visibility.Visible;
            grpAccountForm.Header = "Add New Account";

            txtFirstName.Text = string.Empty;
            txtSurname.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtAddressLine1.Text = string.Empty;
            txtAddressLine2.Text = string.Empty;
            txtCity.Text = string.Empty;
            cbxCounty.SelectedItem = cbxCounty.Items[0];
            rbtAccTypeCurrent.IsChecked = true;
            rbtAccTypeSavings.IsChecked = false;
            txtAccountNumber.Text = string.Empty;
            txtInitialBalance.Text = string.Empty;
            txtOverdraftLimit.Text = string.Empty;

            txtFirstName.IsEnabled = true;
            txtSurname.IsEnabled = true;
            txtInitialBalance.IsEnabled = true;
            rbtAccTypeCurrent.IsEnabled = true;
            rbtAccTypeSavings.IsEnabled = true;
            txtAccountNumber.IsEnabled = true;
            txtSortCode.IsEnabled = true;

            lblOverdraftLimit.Visibility = Visibility.Visible;
            txtOverdraftLimit.Visibility = Visibility.Visible;

            grdFundOptions.Visibility = Visibility.Hidden;
        }


        private void AddNewAccount_Click(object sender, RoutedEventArgs e)
        {
            lblMessage.Visibility = Visibility.Hidden;
            if (account == null)
            {
                account = new Account();

                account.FirstName = txtFirstName.Text;
                account.Surname = txtSurname.Text;
                account.Email = txtEmail.Text;
                account.Phone = txtPhone.Text;
                account.AddressLine1 = txtAddressLine1.Text;
                account.AddressLine2 = txtAddressLine2.Text;
                account.City = txtCity.Text;
                account.County = lstCounty.Find(x => x.Id == ((County)cbxCounty.SelectedItem).Id);
                if (rbtAccTypeCurrent.IsChecked == true)
                {
                    account.AccountType = AccountType.Current;
                    account.OverdraftLimit = decimal.Parse(txtOverdraftLimit.Text);
                }
                else if (rbtAccTypeSavings.IsChecked == true)
                {
                    account.AccountType = AccountType.Savings;
                    account.OverdraftLimit = 0;
                }
                account.AccountNumber = txtAccountNumber.Text;
                account.SortCode = ConfigurationManager.AppSettings["SortCode"].ToString();
                account.InitialBalance = decimal.Parse(txtInitialBalance.Text);

                AccountHandler accountHandler = new AccountHandler();
                accountHandler.Add(account);

                MessageBox.Show("New account has been created.");
                grpAccountForm.Visibility = Visibility.Hidden;

                grdAccountList.ItemsSource = new AccountHandler().GetShowList();

                account = null;
            }
            else
            {
                account.Email = txtEmail.Text;
                account.Phone = txtPhone.Text;
                account.AddressLine1 = txtAddressLine1.Text;
                account.AddressLine2 = txtAddressLine2.Text;
                account.City = txtCity.Text;
                account.County = lstCounty.Find(x => x.Id == ((County)cbxCounty.SelectedItem).Id);
                if (rbtAccTypeCurrent.IsChecked == true)
                {
                    account.OverdraftLimit = decimal.Parse(txtOverdraftLimit.Text);
                }
                else if (rbtAccTypeSavings.IsChecked == true)
                {
                    account.OverdraftLimit = 0;
                }

                AccountHandler accountHandler = new AccountHandler();
                accountHandler.Update(account);

                MessageBox.Show("Account Modified.");
                grpAccountForm.Visibility = Visibility.Hidden;
                grdAccountList.ItemsSource = new AccountHandler().GetShowList();

                account = null;
            }
        }

        private void EditAccount_Click(object sender, SelectionChangedEventArgs e)
        {
            lblMessage.Visibility = Visibility.Hidden;
            if (e.AddedItems.Count > 0)
            {
                string accountNumber = ((Account)e.AddedItems[0]).AccountNumber;
                account = new AccountHandler().GetByAccountNumber(accountNumber);

                grpAccountForm.Visibility = Visibility.Visible;
                grpAccountForm.Header = "Edit Account";

                txtFirstName.Text = account.FirstName;
                txtSurname.Text = account.Surname;
                txtEmail.Text = account.Email;
                txtPhone.Text = account.Phone;
                txtAddressLine1.Text = account.AddressLine1;
                txtAddressLine2.Text = account.AddressLine2;
                txtCity.Text = account.City;
                cbxCounty.SelectedValue = account.County.Id;

                if (account.AccountType == AccountType.Current)
                {
                    rbtAccTypeCurrent.IsChecked = true;
                    rbtAccTypeSavings.IsChecked = false;

                    lblOverdraftLimit.Visibility = Visibility.Visible;
                    txtOverdraftLimit.Visibility = Visibility.Visible;
                }
                else if (account.AccountType == AccountType.Savings)
                {
                    rbtAccTypeCurrent.IsChecked = false;
                    rbtAccTypeSavings.IsChecked = true;

                    lblOverdraftLimit.Visibility = Visibility.Hidden;
                    txtOverdraftLimit.Visibility = Visibility.Hidden;
                }

                txtAccountNumber.Text = account.AccountNumber;
                txtInitialBalance.Text = account.InitialBalance.ToString();
                txtOverdraftLimit.Text = account.OverdraftLimit.ToString();

                txtFirstName.IsEnabled = false;
                txtSurname.IsEnabled = false;
                txtInitialBalance.IsEnabled = false;
                rbtAccTypeCurrent.IsEnabled = false;
                rbtAccTypeSavings.IsEnabled = false;
                txtAccountNumber.IsEnabled = false;
                txtSortCode.IsEnabled = false;

                btnAddNewAccount.Content = "Update Account";

                grdFundOptions.Visibility = Visibility.Visible;
            }
        }

        private void rbtAccTypeCurrent_Checked(object sender, RoutedEventArgs e)
        {
            lblOverdraftLimit.Visibility = Visibility.Visible;
            txtOverdraftLimit.Visibility = Visibility.Visible;
        }

        private void rbtAccTypeSavings_Checked(object sender, RoutedEventArgs e)
        {
            lblOverdraftLimit.Visibility = Visibility.Hidden;
            txtOverdraftLimit.Visibility = Visibility.Hidden;
        }

        private void LodgeFund_Click(object sender, RoutedEventArgs e)
        {
            LodgeWithdraw frmLodgeWithdraw = new LodgeWithdraw(account, BalanceAction.Lodgement);
            frmLodgeWithdraw.Closed += (s, eventarg) =>
            {
                txtInitialBalance.Text = frmLodgeWithdraw.updatedInitialBalance.ToString();
                grdAccountList.ItemsSource = new AccountHandler().GetShowList();
            };
            frmLodgeWithdraw.ShowDialog();
        }


        private void mnuMainFileLogout_Click(object sender, RoutedEventArgs e)
        {
            dbsUser = null;
            frmLogin frmLogin = new frmLogin();
            frmLogin.Show();
            this.Close();
        }

        private void mnuMainFileExit_Click(object sender, RoutedEventArgs e)
        {
            dbsUser = null;
            this.Close();
        }
        

        private void WithdrawFund_Click(object sender, RoutedEventArgs e)
        {
            LodgeWithdraw frmLodgeWithdraw = new LodgeWithdraw(account, BalanceAction.Withdrawal);
            frmLodgeWithdraw.Closed += (s, eventarg) =>
            {
                txtInitialBalance.Text = frmLodgeWithdraw.updatedInitialBalance.ToString();
                grdAccountList.ItemsSource = new AccountHandler().GetShowList();
            };
            frmLodgeWithdraw.ShowDialog();
        }

        private void TransferFund_Click(object sender, RoutedEventArgs e)
        {
            frmTransfer frmTransfer = new frmTransfer(account);
            frmTransfer.Closed += (s, eventarg) =>
            {
                txtInitialBalance.Text = frmTransfer.updatedInitialBalance.ToString();
                grdAccountList.ItemsSource = new AccountHandler().GetShowList();
            };
            frmTransfer.ShowDialog();
        }

        private void btnAuditHistory_Click(object sender, RoutedEventArgs e)
        {
            frmAuditHistory frmAuditHistory = new frmAuditHistory(account);
            frmAuditHistory.ShowDialog();
        }
        

        public void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

    }
}
