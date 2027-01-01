using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using S7.Net;
using S7.Net.Types;

namespace Train_Body_Inspection_System.Device
{
    // 外部接入PLC的地址，以及数据块,外部引用在创建连接之前加入判断，需要有东西可以存入，这个也需要数据库
    public class PLCconnectHelper
    {
        private string ip;
        private short rack;
        private short slot;
        private CpuType cpuType;
        private Plc Plc;
        // 轮询读取令牌

        private CancellationTokenSource _dataReadcts;

        public event Action<bool> _PLCDataRecived;

       

        public void Configure(CpuType cpuType, string ip, short rack, short slot)
        {
            this.ip = ip;
            this.rack = rack;
            this.slot = slot;
            this.cpuType = cpuType;

        }

        // 连接
        public bool PLCconnect() 
        {
            // PLCdisconnect();
            Plc.Close();
            Plc = new Plc(cpuType, ip, rack, slot);
            Plc.Open();
            return true;
        }

        // 读取bool
        public async Task  ReadPLCData(string dataregion)
        {
            _dataReadcts = new CancellationTokenSource();
            try
            {        
                   await Task.Run(async  () =>
                    {
                        while (Plc.IsConnected &&! _dataReadcts.IsCancellationRequested)
                        {
                           bool result = (bool)Plc.Read(dataregion);
                            _PLCDataRecived?.Invoke (result);
                            await Task.Delay(1000,_dataReadcts.Token);
                        }
                        
                    }, _dataReadcts.Token);
              

            }
            catch (Exception ex) 
            
            { }
                               
        }
        // 写入   只写一个字节 工况： 一共是16种，正好对应16位
        public async void WritePLCData( DataType dataType, int db, int startByteAdr, byte[] value)
        {
            await Plc.WriteBytesAsync(dataType,db,startByteAdr,value);

        }


        // 断开连接
        public void PLCdisconnect()
        { 
            _dataReadcts.Cancel();
          
            // 3. 再关闭 PLC 连接
            Plc.Close();
        }

    }
}
