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
    public partial class frmAuditHistory : Window
    {
        public Account account;

        public frmAuditHistory(Account _account)
        {
            InitializeComponent();
            account = _account;

            //gbxAuditHistory.Content = "AuditHistory of (" + account.TransferFullInfo + ") ";
            grdAuditHistory.ItemsSource = new TransferAuditHandler().GetTransferAuditListByAccountNumber(account.AccountNumber);
        }
    }
}
