using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using IronPython.Hosting;
using Microsoft.Win32;


namespace Client_Desktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private JobServiceHost hostObj;
        private NetworkingWorker worker;
        private string clientId;
        private int remotingPort;
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            clientId = Guid.NewGuid().ToString();
            remotingPort = 9000 + new Random().Next(0, 1000);

            hostObj = new JobServiceHost();
            RemotingHostHelper.StartTcpRemotingHost(remotingPort, "JobService.rem", hostObj);

            string registryUrl = "http://localhost:5112";
            worker = new NetworkingWorker(registryUrl, clientId, remotingPort);
            worker.Start();

            StatusText.Text = $"Client started: {clientId} on port {remotingPort}";

            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += (s, ev) => JobsCompletedText.Text = $"Jobs Completed: {worker.JobsCompleted}";
            timer.Start();
        }

        private void PublishButton_Click(object sender, RoutedEventArgs e)
        {
            var script = ScriptTextBox.Text;
            if (string.IsNullOrWhiteSpace(script))
            {
                MessageBox.Show("Enter a Python script first!");
                return;
            }

            try
            {
                var engine = Python.CreateEngine();
                engine.CreateScriptSourceFromString(script).Compile();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Script failed Python2 validation: {ex.Message}", "Invalid script", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var base64 = TextEncodingUtils.StringToBase64(script);
            var sha = CryptoUtils.Sha256(System.Text.Encoding.UTF8.GetBytes(base64));
            var id = hostObj.PublishJob(base64, sha, clientId);

            MessageBox.Show($"Published job ID: {id}");

        }
    }
}
