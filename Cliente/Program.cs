// ****************************************************************
// Practica 07
// Johan Aguirre
// Fecha de realizacion: 30/11/2026
// Fecha de entrega: 30/11/2026
// Resultados:
// * Se clono en Visual Studio el repositorio AD_PA01_2024A desde un
//   fork en GitHub y se modifico el codigo con encabezado y
//   comentarios.
// * Se creo la clase Protocolo con los metodos HazOperacion y
//   ResolverPedido, y el cliente y el servidor pasaron a usarla en
//   lugar de Pedido y Respuesta.
// * Se corrigio el problema del servidor y los cambios se subieron
//   al repositorio de GitHub con commit y push.
// Conclusiones:
// Johan Aguirre
// * En conclusion, GitHub permite guardar el historial de cambios
//   del proyecto con commits y trabajar sobre una copia propia
//   mediante un fork sin afectar el repositorio original.
// * En sintesis, mover HazOperacion y ResolverPedido a la clase
//   Protocolo separa la logica del protocolo del cliente y del
//   servidor, y evita repetir codigo en los dos.
// Recomendaciones:
// Johan Aguirre
// * Se recomienda hacer commits pequenos con un mensaje claro cada
//   vez que se termina un cambio, para poder volver atras si algo
//   falla.
// * Es recomendable comentar cada clase y cada metodo al escribirlo
//   y no al final, para que el codigo se entienda cuando otra
//   persona lo revise.
// ****************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cliente
{
    // Clase que contiene el punto de entrada del cliente
    static class Program
    {
        // Metodo principal que inicia la aplicacion de Windows Forms
        [STAThread]
        static void Main()
        {
            // Activa el estilo visual de Windows en los controles
            Application.EnableVisualStyles();
            // Usa el motor de texto de los controles de Windows Forms
            Application.SetCompatibleTextRenderingDefault(false);
            // Abre el formulario principal y mantiene la aplicacion en ejecucion
            Application.Run(new FrmValidador());
        }
    }
}
