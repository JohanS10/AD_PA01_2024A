using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Net;
using System.Net.Sockets;
using Protocolo;

namespace Servidor
{
    // Servidor TCP que atiende a varios clientes a la vez usando hilos
    class Servidor
    {
        // Escucha las conexiones nuevas de los clientes
        private static TcpListener escuchador;

        // Metodo principal que inicia el servidor y acepta clientes
        static void Main(string[] args)
        {
            try
            {
                // Escucha en el puerto 8080 por todas las interfaces de red
                escuchador = new TcpListener(IPAddress.Any, 8080);
                escuchador.Start();
                Console.WriteLine("Servidor inició en el puerto 8080...");

                // Espera clientes sin parar
                while (true)
                {
                    // Acepta la conexion de un cliente
                    TcpClient cliente = escuchador.AcceptTcpClient();
                    Console.WriteLine("Cliente conectado, puerto: {0}", cliente.Client.RemoteEndPoint.ToString());
                    // Crea un hilo para atender a ese cliente
                    Thread hiloCliente = new Thread(ManipuladorCliente);
                    hiloCliente.Start(cliente);
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Error de socket al iniciar el servidor: " +
                    ex.Message);
            }
            finally
            {
                // Cierra el escuchador al terminar
                escuchador?.Stop();
            }
        }

        // Atiende a un cliente, recibe sus pedidos y envia las respuestas
        private static void ManipuladorCliente(object obj)
        {
            TcpClient cliente = (TcpClient)obj;
            NetworkStream flujo = null;
            try
            {
                flujo = cliente.GetStream();
                byte[] bufferTx;
                byte[] bufferRx = new byte[1024];
                int bytesRx;

                // Lee mientras el cliente siga conectado
                while ((bytesRx = flujo.Read(bufferRx, 0, bufferRx.Length)) > 0)
                {
                    // Convierte los bytes recibidos en texto y luego en un pedido
                    string mensajeRx =
                        Encoding.UTF8.GetString(bufferRx, 0, bytesRx);
                    Pedido pedido = Pedido.Procesar(mensajeRx);
                    Console.WriteLine("Se recibio: " + pedido);

                    // Resuelve el pedido con la clase Protocolo
                    string direccionCliente =
                        cliente.Client.RemoteEndPoint.ToString();
                    Respuesta respuesta = Protocolo.Protocolo.ResolverPedido(pedido, direccionCliente);
                    Console.WriteLine("Se envió: " + respuesta);

                    // Envia la respuesta al cliente
                    bufferTx = Encoding.UTF8.GetBytes(respuesta.ToString());
                    flujo.Write(bufferTx, 0, bufferTx.Length);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al manejar el cliente: " + ex.Message);
            }
            finally
            {
                // Cierra la conexion con el cliente
                flujo?.Close();
                cliente?.Close();
            }
        }

    }
}