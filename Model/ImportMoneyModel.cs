using System;
using System.Collections.Generic;

namespace MonthlyExpense
{
    public partial class ImportMoneyModel
    {
        public int ID { get; set; } // int, not null
        public int? TypeMoneyID { get; set; } // int, null
        public DateTime DateImport { get; set; } // datetime, not null
        public long? TotalMoney { get; set; } // bigint, null
        public string Decription { get; set; } // nvarchar(250), null
    }
    public enum ImportMoneyModel_Enum{
        ID,
        DateImport,
        TotalMoney,
        Decription,
        TypeMoneyID,
        }
}
