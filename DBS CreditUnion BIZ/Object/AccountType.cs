using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBS_CreditUnion_BIZ
{
    public enum AccountType
    {
        [Description("Current")]
        Current = 1,
        [Description("Savings")]
        Savings = 2
    }
}
