using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Opc.UaFx.Client;

namespace IndusDesk_Monitor.OPCUA
{
    public class OpcUaClient
    {


        private OpcClient ?_client;
        private readonly string endpoint = "opc.tcp://DESKTOP-DGJE2GS:53530/OPCUA/SimulationServer";
        public bool _isConnect = false;

        public bool Connect()
        {

            _client = new OpcClient(endpoint);
            _client.Connect();

            _isConnect = true;
            return (_isConnect);
            
        }

        public double ReadNode(string nodeId)
        {
            if (_isConnect)
            {
                var value = _client.ReadNode(nodeId);
                return Convert.ToDouble(value.Value);
            }
            else
            {
                throw new InvalidOperationException("Opc Ua Client not connected");
            }
        }

        public void Disconnect()
        {
            if (_isConnect)
            {
                _client.Disconnect();
            }
        }
    }
}
