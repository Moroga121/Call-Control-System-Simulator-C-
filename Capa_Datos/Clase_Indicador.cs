using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Datos
{
    public class Clase_Indicador
    {

        public string EnviarTrama(string json)
        {
            try
            {
                TcpClient client = new TcpClient("127.0.0.1", 9000);
                NetworkStream stream = client.GetStream();

                byte[] data = Encoding.UTF8.GetBytes(json);
                stream.Write(data, 0, data.Length);

                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string respuesta = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                stream.Close();
                client.Close();

                return respuesta;
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }


    }
}
