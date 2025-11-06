using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examencorregido
{
    public partial class Form1 : Form
    {
        delegate void SetTextDelegate(string value);

        public SerialPort ArduinoPort { get; }

        private ErrorProvider errorProvider1;

        public Form1()
        {
            InitializeComponent();
            ArduinoPort = new System.IO.Ports.SerialPort();
            ArduinoPort.PortName = "COM8"; //Determinado directamente por cada equipo
            ArduinoPort.BaudRate = 9600;
            ArduinoPort.DataBits = 8;
            ArduinoPort.ReadTimeout = 500;
            ArduinoPort.WriteTimeout = 500;
            ArduinoPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
            this.btnConectar.Click += btnConectar_Click;

            this.errorProvider1 = new System.Windows.Forms.ErrorProvider();

            this.txtNombre.Leave += new System.EventHandler(this.txtNombre_Leave);
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);

            this.txtFecha.Leave += new System.EventHandler(this.txtFecha_Leave);
            this.txtFecha.TextChanged += new System.EventHandler(this.txtFecha_TextChanged);
        }
        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            string dato = ArduinoPort.ReadLine();
            EscribirTxt(dato);
        }
        private void EscribirTxt(string dato)
        {
            if (InvokeRequired)
            {
                try
                {
                    Invoke(new SetTextDelegate(EscribirTxt), dato);
                }
                catch
                {
                    System.Console.WriteLine("Error");
                }
            }
            else
            {
                lblTemperatura.Text = dato;
            }
        }
        private void btnConectar_Click(object sender, EventArgs e)
        {
            btnDesconectar.Enabled = true;
            try
            {
                if (!ArduinoPort.IsOpen)
                {
                    ArduinoPort.Open();
                }
                if (int.TryParse(txtlimite.Text, out int temperaturaLimit))
                {
                    string LimiteString = temperaturaLimit.ToString();
                    ArduinoPort.Write(LimiteString);
                }
                else
                {
                    MessageBox.Show("Ingrese los valores numericos en el limite " +
                      "de temperatura", "Error del Valor", MessageBoxButtons.OK,
                      MessageBoxIcon.Error);
                }
                lblConexion.Text = "Conexión OK";
                lblConexion.ForeColor = System.Drawing.Color.Lime;
            }
            catch
            {
                MessageBox.Show("Configure el puerto de comunicación correcto o Desconecte",
                "Error de Puerto deComunicación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            btnConectar.Enabled = true;
            btnDesconectar.Enabled = false;
            if (ArduinoPort.IsOpen)
            {
                ArduinoPort.Close();
            }
            lblConexion.Text = "Desconectado";
            lblConexion.ForeColor = System.Drawing.Color.Red;
            lblTemperatura.Text = "00.00";
        }

        private void txtNombre_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "El nombre no puede estar vacío.");
            }
            else if (!Regex.IsMatch(txtNombre.Text, @"^[a-zA-Z\s]+$"))
            {
                errorProvider1.SetError(txtNombre, "El nombre solo debe contener letras y espacios.");
            }
            else
            {
                errorProvider1.SetError(txtNombre, null);
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtNombre, null);
        }

        private void txtFecha_Leave(object sender, EventArgs e)
        {
            if (!DateTime.TryParse(txtFecha.Text, out _))
            {
                errorProvider1.SetError(txtFecha, "El formato de fecha no es válido. (ej. 25/12/2025)");
            }
            else
            {
                errorProvider1.SetError(txtFecha, null);
            }
        }

        private void txtFecha_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtFecha, null);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}