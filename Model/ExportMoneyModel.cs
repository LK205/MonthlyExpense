using System;
using System.Collections.Generic;

namespace MonthlyExpense
{
    public partial class ExportMoneyModel
    {
        public int ID { get; set; } // int, not null
        public DateTime DateExport { get; set; } // datetime, not null
        public long? TotalMoney { get; set; } // bigint, null
        public string Decription { get; set; } // nvarchar(250), null
        public int MethodExport { get; set; } // bit, null
        public int? TypeMoneyID { get; set; } // int, null
    }
    public enum ExportMoneyModel_Enum{
        ID,
        DateExport,
        TotalMoney,
        Decription,
        IsCash,
        TypeMoneyID,
        }
}
