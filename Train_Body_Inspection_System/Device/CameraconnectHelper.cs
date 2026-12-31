using RtspClientSharp;
using RtspClientSharp.RawFrames;
using RtspClientSharp.RawFrames.Video;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
namespace Train_Body_Inspection_System.Device
{
    public class CameraconnectHelper
    {
        private string _rtspurl;
        private string _username;
        private string _password;

        private IRtspClient _rtspClient;
        public CameraconnectHelper(string rtspurl, string username,string password) 
        {
           _rtspurl = rtspurl;
           _username = username;
           _password = password;
        }
        // 连接 

        public void connection()
        {
            NetworkCredential credentials = new NetworkCredential();
            if (!string.IsNullOrEmpty(_username))
            {
                 credentials = new NetworkCredential
                {
                    UserName = _username,
                    Password = _password
                };
             }
             var connectionParameters = new ConnectionParameters(new Uri(_rtspurl), credentials)
            {
                
                RtpTransport = RtpTransportProtocol.TCP
            };
                                    
            _rtspClient = new RtspClient(connectionParameters);
            

        }

        // 获取摄像机的图片
        public void GetImage()
        {

        }
        // 断开连接
        public void disconnection()
        {

        }


    }
}
