using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace Protocolo
{
    public class Protocolo
    {
        // --- Lado cliente -------------------------------------------
        // El cliente construye el mensaje como string y recibe string
        public static string HazOperacion(
            string comando,
            string[] parametros,
            NetworkStream flujo)
        {
            if (flujo == null)
                throw new InvalidOperationException("No hay conexión activa.");

            string mensajeTx = comando + " " + string.Join(" ", parametros);
            byte[] bufferTx = Encoding.UTF8.GetBytes(mensajeTx);
            flujo.Write(bufferTx, 0, bufferTx.Length);

            byte[] bufferRx = new byte[1024];
            int bytesRx = flujo.Read(bufferRx, 0, bufferRx.Length);
            return Encoding.UTF8.GetString(bufferRx, 0, bytesRx);
        }

        // --- Lado servidor -------------------------------------------
        // El servidor recibe el string crudo y devuelve el string de respuesta
        public static string ResolverPedido(string mensajeRx, string direccionCliente, Dictionary<string, int> listadoClientes)
        {
            Pedido pedido = Pedido.Procesar(mensajeRx);

            Respuesta respuesta = new Respuesta
            {
                Estado = "NOK",
                Mensaje = "Comando no reconocido"
            };

            switch (pedido.Comando)
            {
                case "INGRESO":
                    if (pedido.Parametros.Length == 2 &&
                        pedido.Parametros[0] == "root" &&
                        pedido.Parametros[1] == "admin20")
                    {
                        respuesta = new Respuesta
                        {
                            Estado = "OK",
                            Mensaje = "ACCESO_CONCEDIDO"
                        };
                    }
                    else
                    {
                        respuesta = new Respuesta
                        {
                            Estado = "NOK",
                            Mensaje = "ACCESO_NEGADO"
                        };
                    }
                    break;

                case "CALCULO":
                    if (pedido.Parametros.Length == 3)
                    {
                        string placa = pedido.Parametros[2];
                        if (ValidarPlaca(placa))
                        {
                            byte indicadorDia = ObtenerIndicadorDia(placa);
                            respuesta = new Respuesta
                            {
                                Estado = "OK",
                                Mensaje = $"{placa} {indicadorDia}"
                            };
                            ContadorCliente(direccionCliente, listadoClientes);
                        }
                        else
                        {
                            respuesta = new Respuesta
                            {
                                Estado = "NOK",
                                Mensaje = "Placa no válida"
                            };
                        }
                    }
                    break;

                case "CONTADOR":
                    if (listadoClientes.ContainsKey(direccionCliente))
                    {
                        respuesta = new Respuesta
                        {
                            Estado = "OK",
                            Mensaje = listadoClientes[direccionCliente].ToString()
                        };
                    }
                    else
                    {
                        respuesta = new Respuesta
                        {
                            Estado = "NOK",
                            Mensaje = "No hay solicitudes previas"
                        };
                    }
                    break;
            }

            return respuesta.ToString();
        }

        // -- Helpers privados -------------------------------------------
        private static bool ValidarPlaca(string placa)
        {
            return Regex.IsMatch(placa, @"^[A-Z]{3}[0-9]{4}$");
        }

        private static byte ObtenerIndicadorDia(string placa)
        {
            int ultimoDigito = int.Parse(placa.Substring(6, 1));
            switch (ultimoDigito)
            {
                case 1: case 2: return 0b00100000; // Lunes
                case 3: case 4: return 0b00010000; // Martes
                case 5: case 6: return 0b00001000; // Miércoles
                case 7: case 8: return 0b00000100; // Jueves
                case 9: case 0: return 0b00000010; // Viernes
                default: return 0;
            }
        }

        private static void ContadorCliente(string direccionCliente, Dictionary<string, int> listadoClientes)
        {
            if (listadoClientes.ContainsKey(direccionCliente))
                listadoClientes[direccionCliente]++;
            else
                listadoClientes[direccionCliente] = 1;
        }
    }
}
