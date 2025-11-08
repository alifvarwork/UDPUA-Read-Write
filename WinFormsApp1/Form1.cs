using Opc.Ua;
using Opc.UaFx;
using Opc.UaFx.Client;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            var opcUrl = "opc.tcp://127.0.0.1:49320"; // Adjust the URL as needed
            var nodeId = "ns=2;s=Simulation Examples.Functions.TestTxt"; // Adjust the NodeId as needed
            var client = new OpcClient(opcUrl);
            client.Connect();
            var status = client.WriteNode(nodeId, txtWrite.Text);
            client.Disconnect();

        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            var opcUrl = "opc.tcp://127.0.0.1:49320"; // Adjust the URL as needed
            var nodeId = "ns=2;s=Simulation Examples.Functions.TestTxt"; // Adjust the NodeId as needed
            var client = new OpcClient(opcUrl);
            client.Connect();

            var temperture = client.ReadNode(nodeId);

            txtRead.Text = temperture.ToString();

            client.Disconnect();
        }
    }
}
