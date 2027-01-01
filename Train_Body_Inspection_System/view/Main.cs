using S7.Net;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Train_Body_Inspection_System.common;
using Train_Body_Inspection_System.Device;

namespace Train_Body_Inspection_System.view
{
    public partial class Main : UIPage
    {
        
        private Action<object> PLCaction;
        
        #region class初始化
        // 初始化
        private PLCconnectHelper PLCconnectHelper;
        #endregion
        public Main()
        {
            InitializeComponent();
            PLCconnectHelper = new PLCconnectHelper();
        }

        private void uiButton3_Click(object sender, EventArgs e)
        {

        }
        // 连接PLC
        private void uiButton1_Click(object sender, EventArgs e)
        {
            PLCconnectHelper.Configure(GetParameterData.CpuType, GetParameterData.PLCip,GetParameterData.PLCrack,GetParameterData.PLCslot);
            if (PLCconnectHelper.PLCconnect())
            {
                uiLight1.State = UILightState.On;
            }
          
        }
    }
}
