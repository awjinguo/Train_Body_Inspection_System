using Sunny.UI;
using surface_defect.Helper;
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
using Train_Body_Inspection_System.view;

namespace Train_Body_Inspection_System
{
    public partial class Form1 : UIForm
    {
        private Main Main = new Main();
        private HistoryData HistoryData = new HistoryData();
        private ParameterSettings ParameterSettings = new ParameterSettings();
        private PositionCalibration PositionCalibration = new PositionCalibration();

        public Form1()
        {
            InitializeComponent();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            FormHelper.FormShow(Main, panel2);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FormHelper.FormShow(Main, panel2);
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            FormHelper.FormShow(HistoryData, panel2);
        }

        private void uiButton3_Click(object sender, EventArgs e)
        {
            FormHelper.FormShow(ParameterSettings, panel2);
        }

        private void uiButton4_Click(object sender, EventArgs e)
        {
            FormHelper.FormShow(PositionCalibration, panel2); 
        }
        private void refreshMainmodel()
        {
            
        }
    }
}
