using DBS_CreditUnion_DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBS_CreditUnion_BIZ
{
 public   class AccountHandler
    {
        DAO dao = new DAO();
        public bool Add(Account account)
        {
            SqlCommand cmd = dao.OpenCon().CreateCommand();
            cmd.CommandText = "AddAccount";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FirstName", account.FirstName);
            cmd.Parameters.AddWithValue("@Surname", account.Surname);
            cmd.Parameters.AddWithValue("@Email", account.Email);
            cmd.Parameters.AddWithValue("@Phone", account.Phone);
            cmd.Parameters.AddWithValue("@AddressLine1", account.AddressLine1);
            cmd.Parameters.AddWithValue("@AddressLine2", account.AddressLine2);
            cmd.Parameters.AddWithValue("@City", account.City);
            cmd.Parameters.AddWithValue("@CountyId", account.County.Id);
            cmd.Parameters.AddWithValue("@AccountType", (int)account.AccountType);
            cmd.Parameters.AddWithValue("@OverdraftLimit", account.OverdraftLimit);
            cmd.Parameters.AddWithValue("@AccountNumber", account.AccountNumber);
            cmd.Parameters.AddWithValue("@SortCode", account.SortCode);
            cmd.Parameters.AddWithValue("@InitialBalance", account.InitialBalance);

            cmd.ExecuteNonQuery();
            dao.CloseCon();
            return true;
        }

        public bool Update(Account account)
        {
            SqlCommand cmd = dao.OpenCon().CreateCommand();
            cmd.CommandText = "UpdateAccount";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", account.Id);
            cmd.Parameters.AddWithValue("@Email", account.Email);
            cmd.Parameters.AddWithValue("@Phone", account.Phone);
            cmd.Parameters.AddWithValue("@AddressLine1", account.AddressLine1);
            cmd.Parameters.AddWithValue("@AddressLine2", account.AddressLine2);
            cmd.Parameters.AddWithValue("@City", account.City);
            cmd.Parameters.AddWithValue("@CountyId", account.County.Id);
            cmd.Parameters.AddWithValue("@OverdraftLimit", account.OverdraftLimit);

            cmd.ExecuteNonQuery();
            dao.CloseCon();
            return true;
        }

        public bool UpdateInitialBalance(Account account, decimal updatedAmount)
        {
            SqlCommand cmd = dao.OpenCon().CreateCommand();
            cmd.CommandText = "UpdateInitialBalance";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", account.Id);
            cmd.Parameters.AddWithValue("@updatedAmount", updatedAmount);

            cmd.ExecuteNonQuery();
            dao.CloseCon();
            return true;
        }

        public bool LodgeMoney(Account account, decimal sentAmount)
        {
            SqlCommand cmd = dao.OpenCon().CreateCommand();
            cmd.CommandText = "LodgeMoney";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", account.Id);
            cmd.Parameters.AddWithValue("@sentAmount", sentAmount);

            cmd.ExecuteNonQuery();
            dao.CloseCon();
            return true;
        }

        public List<Account> GetShowList()
        {
            List<Account> lstAccount = new List<Account>();

            SqlCommand cmd = dao.OpenCon().CreateCommand();
            cmd.CommandText = "GetAccountShowList";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = null;
            dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Account account = new Account();
                account.Id = int.Parse(dr["Id"].ToString());
                account.FirstName = dr["FirstName"].ToString();
                account.Surname = dr["Surname"].ToString();
                account.AccountNumber = dr["AccountNumber"].ToString();
                lstAccount.Add(account);
            }
            dao.CloseCon();
            return lstAccount;
        }

        public Account GetByAccountNumber(string accountNumber)
        {
            Account account = new Account();

            SqlCommand cmd = dao.OpenCon().CreateCommand();
            cmd.CommandText = "GetByAccountNumber";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@accountNumber", accountNumber);

            SqlDataReader dr = null;
            dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                account.Id = int.Parse(dr["Id"].ToString());
                account.FirstName = dr["FirstName"].ToString();
                account.Surname = dr["Surname"].ToString();
                account.AccountNumber = dr["AccountNumber"].ToString();
                account.Email = dr["Email"].ToString();
                account.Phone = dr["Phone"].ToString();
                account.AddressLine1 = dr["AddressLine1"].ToString();
                account.AddressLine2 = dr["AddressLine2"].ToString();
                account.City = dr["City"].ToString();

               County county = new County();
                county.Id = int.Parse(dr["CountyId"].ToString());
                county.Name = dr["CountyName"].ToString();
                account.County = county;

                account.AccountType = (AccountType)(int.Parse(dr["AccountType"].ToString()));

                account.SortCode = dr["SortCode"].ToString();
                account.InitialBalance = decimal.Parse(dr["InitialBalance"].ToString());
                account.OverdraftLimit = decimal.Parse(dr["OverdraftLimit"].ToString());
            }
            dao.CloseCon();
            return account;
        }
    }
}
