using System;
using System.Windows;
using System.IO;
using IndusDesk_Monitor.WebViewHost;
using IndusDesk_Monitor.AppServices;
using IndusDesk_Monitor.OPCUA;



namespace IndusDesk_Monitor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private WebViewBridge? _bridge;
        public MainWindow()
        {
            InitializeComponent();


            Loaded += async (_, __) =>
            {
                await WebView.EnsureCoreWebView2Async();


                var monitoringService = new MonitoringService();
                monitoringService.Connect(); 

                _bridge = new WebViewBridge(WebView.CoreWebView2, monitoringService);

                WebView.NavigationCompleted += (_, __) =>
                {
                    MessageBox.Show("Connexion established, listening.");
                    
                };

                WebView.Source = new Uri("http://localhost:5173");
            };
            
        }


    }
}