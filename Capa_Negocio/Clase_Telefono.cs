using Capa_Datos;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Timers;

namespace Capa_Negocio
{
    public class Clase_Telefono
    {

        Clase_Cliente obj_cliente = new Clase_Cliente();    
        // Diccionario para llevar el estado de cada teléfono
        private Dictionary<int, string> estadosTelefonos = new Dictionary<int, string>();
        public Dictionary<int, int> llamadaDuracion = new Dictionary<int, int>();
        public Dictionary<int, int> llamadaSegMax = new Dictionary<int, int>();

        // ¡Timers por llamada!
        private readonly Dictionary<int, Timer> Temporizador = new Dictionary<int, Timer>();

        // Eventos para la UI
        public event Action<int, string> OnEstadoActualizado;
        public event Action<int, int> OnDuracionActualizada;

        public Clase_Telefono()
        {
            //Guardar los telefonos en una lista y los recorre por medio de la variable 
            foreach (var tel in new[] { 25099234, 50756789, 50212345, 53456789 })
            {
                estadosTelefonos[tel] = "Disponible";
                llamadaDuracion[tel] = 0;
            }
        }

        // Método para iniciar una llamada
        public void IniciarLlamada(int origen, int destino)
        {
            if (origen == destino)
            {
                // No puede llamarse a sí mismo
                OnEstadoActualizado?.Invoke(origen, "Llamada Finalizada");
                return;
            }
            else if (estadosTelefonos[destino] == "Disponible")
            {
                estadosTelefonos[origen] = "Llamando a " + destino;
                estadosTelefonos[destino] = "Recibiendo llamada de \n" + origen;

                // Notifica a la interfaz
                OnEstadoActualizado?.Invoke(origen, estadosTelefonos[origen]);
                OnEstadoActualizado?.Invoke(destino, estadosTelefonos[destino]);
            }
            else
            {
                // Destino ocupado
                OnEstadoActualizado?.Invoke(origen, "El teléfono " + destino + " está ocupado");
            }
        }

        public void ContestarLlamada(int origen, int destino,int seg)
        {
            estadosTelefonos[origen] = $"En llamada con: \n{destino}";
            estadosTelefonos[destino] = $"En llamada con: \n{origen}";
            OnEstadoActualizado?.Invoke(origen, estadosTelefonos[origen]);
            OnEstadoActualizado?.Invoke(destino, estadosTelefonos[destino]);

            var t = new Timer(1000);
            t.AutoReset = true;
            t.Elapsed += (s, e) =>
            {
                llamadaDuracion[origen]++;
                llamadaDuracion[destino]++;
                OnDuracionActualizada?.Invoke(origen, llamadaDuracion[origen]);
                OnDuracionActualizada?.Invoke(destino, llamadaDuracion[destino]);
            };
            t.Start();

            Temporizador[origen] = t;
            Temporizador[destino] = t;
          
            FinalizarLlamadaXtiempo(origen, destino, seg);
        }

        public void FinalizarLlamada(int origen, int destino)
        {
            if (Temporizador.TryGetValue(origen, out var t))
            {
                t.Stop();
                t.Dispose();
                Temporizador.Remove(origen);
                Temporizador.Remove(destino);
            }

            estadosTelefonos[origen] = "Disponible";
            estadosTelefonos[destino] = "Disponible";
            OnEstadoActualizado?.Invoke(origen, "Llamada Finalizada");
            OnEstadoActualizado?.Invoke(destino, "Llamada Finalizada");

            OnDuracionActualizada?.Invoke(origen, llamadaDuracion[origen]);
            OnDuracionActualizada?.Invoke(destino, llamadaDuracion[destino]);


            llamadaDuracion[origen] = 0;
            llamadaDuracion[destino] = 0;

        }

        public void FinalizarLlamadaXtiempo(int origen, int destino, int maxSegs)
        {
            // Crea un timer de una sola pasada
            var autoHang = new Timer(maxSegs * 1000) { AutoReset = false };
            autoHang.Elapsed += (s, e) =>
            {
                FinalizarLlamada(origen, destino);
                obj_cliente.Enviar(true, llamadaDuracion[origen]);
                autoHang.Dispose();
            };
            autoHang.Start();


        }


      

    }
}