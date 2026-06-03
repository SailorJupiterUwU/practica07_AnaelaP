/*
 Anaela Pozo
Aplicaciones Distribuidas - GR1
03/06/2026
Practica 07
Resultados: 
Cliente TCP que permite validar el dia en el que no circula la placa de un vehículo mediante el ingreso 
de su placa y otros datos. El cliente se conecta a un servidor TCP que procesa la información y devuelve el resultado.
Conclusiones:
- El cliente se conecta correctamente al servidor TCP y puede enviar solicitudes de validación de placas.
- El servidor procesa las solicitudes y devuelve respuestas adecuadas según la lógica implementada.
Recomendaciones:
- Es de buenas prácticas el mantener una clase Protocolo que maneje tanto pedidos como respuesta para una mejor 
escalabilidad del código
- Se recomienda implementar un mecanismo de autenticación más robusto para mejorar la seguridad del sistema.
 */


using System;
using System.Windows.Forms;
using System.Net.Sockets;
using Protocolo;

namespace Cliente
{
    public partial class FrmValidador : Form
    {
        private TcpClient remoto;
        private NetworkStream flujo;

        public FrmValidador()
        {
            InitializeComponent();
        }

        private void FrmValidador_Load(object sender, EventArgs e)
        {
            try
            {
                remoto = new TcpClient("127.0.0.1", 8080);
                flujo = remoto.GetStream();
            }
            catch (SocketException ex)
            {
                MessageBox.Show("No se pudo establecer conexión: " + ex.Message, "ERROR");
            }

            panPlaca.Enabled = false;
            chkLunes.Enabled = false;
            chkMartes.Enabled = false;
            chkMiercoles.Enabled = false;
            chkJueves.Enabled = false;
            chkViernes.Enabled = false;
            chkDomingo.Enabled = false;
            chkSabado.Enabled = false;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtPassword.Text;
            if (usuario == "" || contraseña == "")
            {
                MessageBox.Show("Se requiere usuario y contraseña", "ADVERTENCIA");
                return;
            }

            try
            {
                string respuesta = Protocolo.Protocolo.HazOperacion(
                    "INGRESO",
                    new[] { usuario, contraseña },
                    flujo);

                if (respuesta == "OK ACCESO_CONCEDIDO")
                {
                    panPlaca.Enabled = true;
                    panLogin.Enabled = false;
                    MessageBox.Show("Acceso concedido", "INFORMACIÓN");
                    txtModelo.Focus();
                }
                else
                {
                    panPlaca.Enabled = false;
                    panLogin.Enabled = true;
                    MessageBox.Show("No se pudo ingresar, revise credenciales", "ERROR");
                    txtUsuario.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "ERROR");
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            try
            {
                string respuesta = Protocolo.Protocolo.HazOperacion(
                    "CALCULO",
                    new[] { txtModelo.Text, txtMarca.Text, txtPlaca.Text },
                    flujo);

                var partes = respuesta.Split(' ');
                if (partes[0] == "NOK")
                {
                    MessageBox.Show("Error en la solicitud: " +
                        string.Join(" ", partes, 1, partes.Length - 1), "ERROR");
                    chkLunes.Checked = chkMartes.Checked = chkMiercoles.Checked =
                        chkJueves.Checked = chkViernes.Checked = false;
                    return;
                }

                MessageBox.Show("Se recibió: " + respuesta, "INFORMACIÓN");
                byte resultado = byte.Parse(partes[2]); // "OK ABC1234 32"

                chkLunes.Checked = resultado == 0b00100000;
                chkMartes.Checked = resultado == 0b00010000;
                chkMiercoles.Checked = resultado == 0b00001000;
                chkJueves.Checked = resultado == 0b00000100;
                chkViernes.Checked = resultado == 0b00000010;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "ERROR");
            }
        }

        private void btnNumConsultas_Click(object sender, EventArgs e)
        {
            try
            {
                string respuesta = Protocolo.Protocolo.HazOperacion(
                    "CONTADOR",
                    new[] { "x" },
                    flujo);

                var partes = respuesta.Split(' ');
                if (partes[0] == "NOK")
                {
                    MessageBox.Show("Error: " +
                        string.Join(" ", partes, 1, partes.Length - 1), "ERROR");
                    return;
                }

                MessageBox.Show(
                    "El número de pedidos recibidos en este cliente es " + partes[1],
                    "INFORMACIÓN");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "ERROR");
            }
        }

        private void FrmValidador_FormClosing(object sender, FormClosingEventArgs e)
        {
            flujo?.Close();
            if (remoto != null && remoto.Connected)
                remoto.Close();
        }
    }
}