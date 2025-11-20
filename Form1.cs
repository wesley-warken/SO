using System.IO;
using System.IO.Ports;
using System.Reflection.Metadata;
using System.Windows.Forms;

namespace SerialReader
{
    public partial class FrmInicial : Form
    {
        #region Constant
        private readonly int[] bauldrate = { 9600, 19200, 38400, 116200, 230400, 46500, 921600, 3860000 };
        #endregion
        private SerialPort Serial = new SerialPort();
        #region Local Helpers
        private void UpdateCOMPorts()
        {
            string[] Ports = System.IO.Ports.SerialPort.GetPortNames(); // Busca os nomes das Portas do computador
            CBPort.Items.Clear();
            CBBauldRate.Items.Clear();

            foreach (var item in Ports)
            {
                CBPort.Items.Add(item);
            }
            foreach (var bauld in bauldrate)
            {
                CBBauldRate.Items.Add(bauld.ToString());
            }
        }
        #endregion
        public FrmInicial()
        {
            InitializeComponent();
        }
        private void btnConnect_Click(object sender, EventArgs e)
        {

        }

        private void FrmInicial_Load(object sender, EventArgs e)
        {
            UpdateCOMPorts();
        }
    }
}
