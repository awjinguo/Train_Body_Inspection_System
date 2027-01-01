using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Train_Body_Inspection_System.common;

namespace Train_Body_Inspection_System.view
{
    public partial class ParameterSettings : UIPage
    {
        public ParameterSettings()
        {
            InitializeComponent();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            GetParameterData.PLCip =  textBox1.Text;
            if (short.TryParse(textBox4.Text, out short result))
            {
                GetParameterData.PLCrack = result;

            }
            else 
            {
                GetParameterData.PLCrack = 0;
            }
            if (short.TryParse(textBox5.Text, out short slot))
            {
                GetParameterData.PLCslot = result;

            }
            else
            {
                GetParameterData.PLCslot = 0;
            }
            GetParameterData.camera1adress = textBox2.Text;
            GetParameterData.camera2adress = textBox3.Text;
            GetParameterData.GetCpuTyppe(textBox6.Text);

        }
    }
}
