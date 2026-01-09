using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IndusDesk_Monitor.OPCUA;

namespace IndusDesk_Monitor.AppServices
{
    internal class MonitoringService
    {
        private readonly OpcUaClient _opcUaClient = new OpcUaClient();



       public bool Connect()
        {
           return _opcUaClient.Connect();
        }
        public bool isConnect()
        {
            return _opcUaClient._isConnect;
        }

        public double Read(string nodeId)
        {
            return _opcUaClient.ReadNode(nodeId);
        }

        public void Disconnect()
        {
            _opcUaClient.Disconnect();
        }
        public double ReadTriangle()
        {
            return _opcUaClient.ReadNode("ns=3;i=1006");
        }

    }
}
