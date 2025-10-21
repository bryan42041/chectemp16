using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;
using System.Diagnostics.Eventing.Reader;

namespace chectemp16
{
    public partial class Form1 : Form
    {
        delegate void setTextDelegate(string value);
        public SerialPort ArduinoPort { get; }

        public Form1()
        {
            InitializeComponent();
            this.button2.Enabled = false;
            this.button2.BackColor = System.Drawing.Color.Gray;
            ArduinoPort = new System.IO.Ports.SerialPort();
            ArduinoPort.PortName = "COM10";
            ArduinoPort.BaudRate = 9600;
            ArduinoPort.DataBits = 8;
            ArduinoPort.ReadTimeout = 500;
            ArduinoPort.WriteTimeout = 500;
            ArduinoPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
            this.button1.Click += button1_Click;
        }

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            string dato = ArduinoPort.ReadLine();
            EscribirText(dato);  // ← antes decía EscribirTxt (no existía)
        }

        private void EscribirText(string dato)
        {
            if (InvokeRequired)
            {
                try
                {
                    Invoke(new setTextDelegate(EscribirText), dato);
                }
                catch
                {
                    System.Console.WriteLine("Error");
                }
            }
            else
            {
                LBtemperatura.Text = dato;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = true;
            try
            {
                if (!ArduinoPort.IsOpen)   // ← antes decía if (ArduinoPort.IsOpen)
                {
                    ArduinoPort.Open();
                }

                if (int.TryParse(tblimite.Text, out int temperaturaLimt))  // ← corregido TryParse
                {
                    string LimiteString = temperaturaLimt.ToString();
                    ArduinoPort.Write(LimiteString);
                }
                else
                {
                    MessageBox.Show("Ingrese los valores numéricos en el límite de temperatura",
                        "Error del valor", MessageBoxButtons.OK, MessageBoxIcon.Warning);  // ← corregido MessageBox
                }

                LBconexion.Text = "Conexión OK";
                LBconexion.ForeColor = System.Drawing.Color.Lime;
            }
            catch
            {
                MessageBox.Show("Configure el puerto de comunicación correcto o desconecte",
                    "Error de puerto de comunicación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            button2.Enabled = false;
            if (ArduinoPort.IsOpen)
            {
                ArduinoPort.Close();
            }
            LBconexion.Text = "Desconectado";
            LBconexion.ForeColor = System.Drawing.Color.Red;
            label4.Text = "31.:80";
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
