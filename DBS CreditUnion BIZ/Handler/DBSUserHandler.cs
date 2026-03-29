using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using DBS_CreditUnion_DAL;


namespace DBS_CreditUnion_BIZ
{
   public class DBSUserHandler
    {
        DAO dao = new DAO();
        HashCode hc = new HashCode();

        public bool Login(string username, string password)
        {
            SqlCommand cmd = dao.OpenCon().CreateCommand();
            cmd.CommandText = "LoginDBSUser";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@txtUser", username);
            cmd.Parameters.AddWithValue("@txtPass", hc.PassHash(password));

            SqlDataReader dr = null;
            dr = cmd.ExecuteReader();
            

            if (dr.Read())
            {
                dao.CloseCon();
                return true;
            }
            else
            {
                dao.CloseCon();
                return false;
            }
        }

        public DBSUser GetByUsername(string username)
        {
            DBSUser dbsUser = new DBSUser();
            SqlCommand cmd = dao.OpenCon().CreateCommand();
            cmd.CommandText = "GetDBSUser";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@username", username);

            SqlDataReader dr = null;
            dr = cmd.ExecuteReader();
            

            if (dr.Read())
            {
                dbsUser.UserId =int.Parse(dr["Id"].ToString());
                dbsUser.Username = dr["Username"].ToString();

                dao.CloseCon();
                return dbsUser;
            }
            else
            {
                dao.CloseCon();
                throw new Exception("Fatal Error - Username cannot be found.");
            }
        }
    }
}
