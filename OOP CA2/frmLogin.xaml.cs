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
using System.Windows.Shapes;
using System.Data;
using DBS_CreditUnion_BIZ;

namespace OOP_CA2
{
    /// <summary>
    /// Interaction logic for frmLogin.xaml
    /// </summary>
    public partial class frmLogin : Window
    {
        public static DBSUser dbsUser;
        public static MainWindow frmMain;
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            DBSUserHandler dbsUserHandler = new DBSUserHandler();

            bool tryLogin = dbsUserHandler.Login(txtUser.Text, txtPass.Password);

            if(tryLogin)
            {
                MessageBox.Show("Login Succesful");
                txtPass.Clear();

                dbsUser = dbsUserHandler.GetByUsername(txtUser.Text);

                frmMain = new MainWindow(dbsUser);
                this.Close();
                frmMain.ShowDialog();
            }
            else
            {
                MessageBox.Show("Invalid Login");
            }
        }

        private void btnLoginExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
