using System;
using System.Collections.Generic;

namespace MonthlyExpense
{
    public partial class ConfigModel
    {
        public int ID { get; set; } // int, not null
        public string Password { get; set; } // nvarchar(250), null
        public long? TotalCash { get; set; } // bigint, null
        public long? MoneyRemaining { get; set; } // bigint, null
    }
    public enum ConfigModel_Enum{
        ID,
        Password,
        TotalCash,
        MoneyRemaining,
        }
}
