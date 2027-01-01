using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using S7.Net;

namespace Train_Body_Inspection_System.common
{
    public static class GetParameterData
    {
        // PLC's DATA string ip, short rack, short slot
        public static string PLCip = "";

        public static CpuType CpuType;
        public static short PLCrack ;
        public static short PLCslot ;
        public static string camera1adress = "";
        public static string camera2adress = "";
        public static string rtspusername = "";

        public static string rtsppassword = "";

        public static void GetCpuTyppe(string _CpuType)
        {
          
            CpuType = (CpuType)Enum.Parse(typeof(CpuType), "S71200", ignoreCase: true);
            
        }

    }
}
