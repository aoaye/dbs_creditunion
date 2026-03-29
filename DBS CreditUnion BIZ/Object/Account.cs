using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBS_CreditUnion_BIZ
{
   public class Account
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public County County { get; set; }
        public AccountType AccountType { get; set; }
        public string AccountNumber { get; set; }
        public string SortCode { get; set; }
        public decimal InitialBalance { get; set; }
        public decimal OverdraftLimit { get; set; }

        public string TransferFullInfo { get { return AccountNumber + " " + FirstName + " " + Surname; }  }
        
    }
}
