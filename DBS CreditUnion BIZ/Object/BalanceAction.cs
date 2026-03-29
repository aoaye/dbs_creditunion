using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBS_CreditUnion_BIZ
{
    public enum BalanceAction
    {
        [Description("Lodgement")]
        Lodgement = 1,
        [Description("Withdrawal")]
        Withdrawal = 2
    }
}
