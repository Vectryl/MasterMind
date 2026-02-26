using System;
using System.Collections.Generic;
using System.Text;

namespace MasterMindMobile.Helpers
{
    public class GlobalValues
    {
        public static bool IsSignedIn { get; set; } = false;
        public static string SessionToken { get; set; } = string.Empty;
        public static string ServerAddress {  get; set; } = string.Empty;
    }
}
