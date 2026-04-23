using System;
using System.Collections.Generic;

namespace MonthlyExpense
{
    public partial class TypeMoneyModel
    {
        public int ID { get; set; } // int, not null
        public string TypeName { get; set; } // nvarchar(250), null
        /// <summary>
        /// 1: Thu nhập, 2: Chi tiêu
        /// </summary>
        public int? MoneyType { get; set; } // int, null
    }
    public enum TypeMoneyModel_Enum{
        ID,
        TypeName,
        MoneyType,
        }
}
