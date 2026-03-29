using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBS_CreditUnion_DAL;

namespace DBS_CreditUnion_BIZ
{
  public  class CountyHandler
    {
        DAO dao = new DAO();
        public List<County> GetList()
        {
            List<County> lstCounty = new List<County>();

            SqlCommand cmd = dao.OpenCon().CreateCommand();
            cmd.CommandText = "GetCountyList";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = null;
            dr = cmd.ExecuteReader();


            while (dr.Read())
            {
                County county = new County();
                county.Id = int.Parse(dr["Id"].ToString());
                county.Name = dr["Name"].ToString();
                lstCounty.Add(county);
            }
            dao.CloseCon();
            return lstCounty;
        }
    }
}
