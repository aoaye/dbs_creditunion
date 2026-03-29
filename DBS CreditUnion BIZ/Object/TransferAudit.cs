using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBS_CreditUnion_BIZ
{
   public class TransferAudit
    {
        public int Id { get; set; }
        public string SenderAccountNumber { get; set; }
        public string DestSortCode { get; set; }
        public string DestAccountNumber { get; set; }
        public decimal TransferAmount { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
