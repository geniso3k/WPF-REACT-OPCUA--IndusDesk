using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Channels;
using System.Text;
using System.Text.Json;
using System.Windows;
using IndusDesk_Monitor.AppServices;
using Microsoft.Web.WebView2.Core;


namespace IndusDesk_Monitor.WebViewHost
{
    internal class WebViewBridge
    {

        private readonly MonitoringService _monitoringService;
        private readonly CoreWebView2 _webView;

        public WebViewBridge(CoreWebView2 webView, MonitoringService monitor)
        {
            _webView = webView;
            _monitoringService = monitor;
            webView.WebMessageReceived += OnWebMessageReceived;

        }
        private void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            var json = e.WebMessageAsJson;
            var received = JsonSerializer.Deserialize<Message>(json);
            Message send = new Message
            {
                Type = "ERROR",
                Information = null
            };
            

            if (received != null)
            {
                switch (received.Type)
                {
                    case "isConnected":

                            send = new Message
                            {
                                Type = "isConnected",
                                Information =  _monitoringService.isConnect()
                            };
                        
                         break;
                    case "temperature":
                        var temperature = _monitoringService.ReadTriangle();
                        send = new Message
                        {
                            Type = "temperature",
                            Information = temperature
                        };
                        break;
                }
            }

            _webView.PostWebMessageAsJson(

                    JsonSerializer.Serialize(send)

                );

        }
    }
}
