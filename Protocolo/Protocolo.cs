using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace Protocolo
{
    // Representa lo que el cliente pide al servidor
    public class Pedido
    {
        // Nombre de la operacion, por ejemplo INGRESO
        public string Comando { get; set; }
        // Datos que acompanan al comando
        public string[] Parametros { get; set; }

        // Convierte el texto recibido en un pedido
        public static Pedido Procesar(string mensaje)
        {
            // El primer elemento es el comando y el resto son los parametros
            var partes = mensaje.Split(' ');
            return new Pedido
            {
                Comando = partes[0].ToUpper(),
                Parametros = partes.Skip(1).ToArray()
            };
        }

        // Devuelve el pedido como texto para enviarlo por la red
        public override string ToString()
        {
            return $"{Comando} {string.Join(" ", Parametros)}";
        }
    }

    // Representa lo que el servidor contesta al cliente
    public class Respuesta
    {
        // Indica si salio bien o mal, por ejemplo OK o NOK
        public string Estado { get; set; }
        // Detalle de la respuesta
        public string Mensaje { get; set; }

        // Devuelve la respuesta como texto para enviarla por la red
        public override string ToString()
        {
            return $"{Estado} {Mensaje}";
        }
    }

    // Clase que reune la logica del protocolo para el cliente y el servidor
    public class Protocolo
    {
        // Guarda cuantos calculos pidio cada cliente
        private static Dictionary<string, int> listadoClientes
            = new Dictionary<string, int>();

        // Parte del cliente: envia el pedido al servidor y devuelve la respuesta
        public static Respuesta HazOperacion(Pedido pedido, NetworkStream flujo)
        {
            // Envia el pedido como texto
            byte[] bufferTx = Encoding.UTF8.GetBytes(pedido.ToString());
            flujo.Write(bufferTx, 0, bufferTx.Length);

            // Espera la respuesta del servidor
            byte[] bufferRx = new byte[1024];
            int bytesRx = flujo.Read(bufferRx, 0, bufferRx.Length);
            string mensaje = Encoding.UTF8.GetString(bufferRx, 0, bytesRx);

            // Separa el estado del mensaje
            string[] partes = mensaje.Split(' ');
            return new Respuesta
            {
                Estado = partes[0],
                Mensaje = string.Join(" ", partes.Skip(1))
            };
        }

        // Parte del servidor: resuelve el pedido segun el comando
        public static Respuesta ResolverPedido(Pedido pedido, string direccionCliente)
        {
            // Respuesta por defecto si el comando no existe
            Respuesta respuesta = new Respuesta
            { Estado = "NOK", Mensaje = "Comando no reconocido" };

            switch (pedido.Comando)
            {
                case "INGRESO":
                    // Revisa el usuario y la contrasena
                    if (pedido.Parametros.Length == 2 &&
                        pedido.Parametros[0] == "root" &&
                        pedido.Parametros[1] == "admin20")
                    {
                        // Concede o niega el acceso al azar
                        respuesta = new Random().Next(2) == 0
                            ? new Respuesta
                            {
                                Estado = "OK",
                                Mensaje = "ACCESO_CONCEDIDO"
                            }
                            : new Respuesta
                            {
                                Estado = "NOK",
                                Mensaje = "ACCESO_NEGADO"
                            };
                    }
                    else
                    {
                        respuesta.Mensaje = "ACCESO_NEGADO";
                    }
                    break;

                case "CALCULO":
                    // Pide modelo, marca y placa
                    if (pedido.Parametros.Length == 3)
                    {
                        string modelo = pedido.Parametros[0];
                        string marca = pedido.Parametros[1];
                        string placa = pedido.Parametros[2];
                        if (ValidarPlaca(placa))
                        {
                            // Calcula el dia de pico y placa y cuenta la consulta
                            byte indicadorDia = ObtenerIndicadorDia(placa);
                            respuesta = new Respuesta
                            {
                                Estado = "OK",
                                Mensaje = $"{placa} {indicadorDia}"
                            };
                            ContadorCliente(direccionCliente);
                        }
                        else
                        {
                            respuesta.Mensaje = "Placa no válida";
                        }
                    }
                    break;

                case "CONTADOR":
                    // Devuelve cuantos calculos hizo este cliente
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
                        respuesta.Mensaje = "No hay solicitudes previas";
                    }
                    break;
            }

            return respuesta;
        }

        // Comprueba que la placa tenga tres letras y cuatro numeros
        private static bool ValidarPlaca(string placa)
        {
            return Regex.IsMatch(placa, @"^[A-Z]{3}[0-9]{4}$");
        }

        // Devuelve el dia de pico y placa segun el ultimo digito
        private static byte ObtenerIndicadorDia(string placa)
        {
            // El ultimo digito esta en la posicion 6 de la placa
            int ultimoDigito = int.Parse(placa.Substring(6, 1));
            switch (ultimoDigito)
            {
                case 1:
                case 2:
                    return 0b00100000; // Lunes
                case 3:
                case 4:
                    return 0b00010000; // Martes
                case 5:
                case 6:
                    return 0b00001000; // Miércoles
                case 7:
                case 8:
                    return 0b00000100; // Jueves
                case 9:
                case 0:
                    return 0b00000010; // Viernes
                default:
                    return 0;
            }
        }

        // Suma uno al contador de calculos del cliente
        private static void ContadorCliente(string direccionCliente)
        {
            if (listadoClientes.ContainsKey(direccionCliente))
            {
                listadoClientes[direccionCliente]++;
            }
            else
            {
                listadoClientes[direccionCliente] = 1;
            }
        }
    }
}