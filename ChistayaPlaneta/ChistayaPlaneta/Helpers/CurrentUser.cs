using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChistayaPlaneta.Helpers
{
    internal class CurrentUser
    {
        public static string EmployeeId { get; set; }
        public static string FullName { get; set; }
        public static string Position { get; set; }
        public static bool IsAuthenticated => !string.IsNullOrEmpty(EmployeeId);

        public static void Clear()
        {
            EmployeeId = null;
            FullName = null;
            Position = null;
        }
    }
}
