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
    public class TransferAuditHandler
    {
        DAO dao = new DAO();

        public bool Add(TransferAudit transferAudit)
        {
            SqlCommand cmd = dao.OpenCon().CreateCommand();
            cmd.CommandText = "AddTransferAudit";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@SenderAccountNumber", transferAudit.SenderAccountNumber);
            cmd.Parameters.AddWithValue("@DestSortCode", transferAudit.DestSortCode);
            cmd.Parameters.AddWithValue("@DestAccountNumber", transferAudit.DestAccountNumber);
            cmd.Parameters.AddWithValue("@TransferAmount", transferAudit.TransferAmount);
            cmd.Parameters.AddWithValue("@ReferenceNumber", transferAudit.ReferenceNumber);

            cmd.ExecuteNonQuery();
            dao.CloseCon();
            return true;
        }

        public List<TransferAudit> GetTransferAuditListByAccountNumber(string accountNumber)
        {
            List<TransferAudit> transferAuditList = new List<TransferAudit>();

            SqlCommand cmd = dao.OpenCon().CreateCommand();
            cmd.CommandText = "GetTransferAuditListByAccountNumber";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@accountNumber", accountNumber);

            SqlDataReader dr = null;
            dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                TransferAudit transferAudit = new TransferAudit();

                transferAudit.Id = int.Parse(dr["Id"].ToString());
                transferAudit.SenderAccountNumber = dr["SenderAccountNumber"].ToString();
                transferAudit.DestSortCode = dr["DestSortCode"].ToString();
                transferAudit.DestAccountNumber = dr["DestAccountNumber"].ToString();
                transferAudit.TransferAmount = decimal.Parse(dr["TransferAmount"].ToString());
                transferAudit.ReferenceNumber = dr["ReferenceNumber"].ToString();
                transferAudit.TransactionDate = DateTime.Parse(dr["TransactionDate"].ToString());

                transferAuditList.Add(transferAudit);
            }
            dao.CloseCon();
            return transferAuditList;
        }
    }
}
