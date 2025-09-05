using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;
using Newtonsoft.Json;
using Capa_Datos;
using System.Security.Cryptography;

namespace Capa_Negocio
{
    public class Clase_Cliente
    {

        // Variables de Trabajo

        private static Timer timer;
        private static int segundos = 0;
        private int _num_tel;
        private long _identificadorTarjeta;
        private long _identificadorTelefono;
        private int _num_tel_destino;
        private string _tipoTransaccion;
        private string _latitud;
        private string _longitud;
        private string _region;

        Clase_Indicador datos = new Clase_Indicador();


        public event Action<String> OnTimeMax;


        #region "Propiedades"

        public int Num_tel { get => _num_tel; set => _num_tel = value; }
        public long IdentificadorTarjeta { get => _identificadorTarjeta; set => _identificadorTarjeta = value; }
        public long IdentificadorTelefono { get => _identificadorTelefono; set => _identificadorTelefono = value; }
        public int Num_tel_destino { get => _num_tel_destino; set => _num_tel_destino = value; }
        public string TipoTransaccion { get => _tipoTransaccion; set => _tipoTransaccion = value; }
        public string Latitud { get => _latitud; set => _latitud = value; }
        public string Longitud { get => _longitud; set => _longitud = value; }
        public string Region { get => _region; set => _region = value; }

        #endregion

        #region "Método para Cifrar"

        public string CifrarAES(string dato, string clave)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(clave);
                aes.Mode = CipherMode.ECB;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aes.CreateEncryptor();
                byte[] inputBytes = Encoding.UTF8.GetBytes(dato);
                byte[] encrypted = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);
                return Convert.ToBase64String(encrypted);
            }
        }


        #endregion

        #region "Método para Enviar"

        public string Enviar(bool EsFinalizacion = false,int duracion = 0)
        {

            string claveAES = "MiClave123456789";

            // Cifrar campos sensibles

            string num_tel_cifrado = CifrarAES(_num_tel.ToString(), claveAES);
            string id_chip_cifrado = CifrarAES(_identificadorTarjeta.ToString(), claveAES);
            string id_tel_cifrado = CifrarAES(_identificadorTelefono.ToString(), claveAES);

            var objeto = new
            {
                num_tel = num_tel_cifrado,
                identificadorTarjeta = id_chip_cifrado,
                identificadortelefono = id_tel_cifrado,
                num_tel_destino = _num_tel_destino,
                tipotransaccion = EsFinalizacion ? "finalizacion" : _tipoTransaccion,
                Latitud = _latitud,
                Longitud = _longitud,
                Region = _region,
                duracion = EsFinalizacion ? duracion.ToString() : "0"

            };

            string json = JsonConvert.SerializeObject(objeto);
            return datos.EnviarTrama(json);
        }

        #endregion

        #region Metodo Recibir Validacion

        public String RecibirValidacionEmisor()
        {
            String respuesta = Enviar();
            respuesta = respuesta.Replace('\'', '"');

            try
            {
                Dictionary<string, string> diccionario = JsonConvert.DeserializeObject<Dictionary<string, string>>(respuesta);

                if (diccionario.TryGetValue("status", out var statusObj)
                    && statusObj?.ToString() == "OK")
                {
                    if (diccionario.TryGetValue("saldo", out var saldoObj))
                    {
                        return "Su saldo es:\n" + saldoObj;
                    }
                    else if (diccionario.TryGetValue("tiempo_maximo", out var tiempoObj))
                    {
                        return "OK," + SegundosMaximos(tiempoObj);
                    }
                    else
                    {
                        return "No se pudo realizar \nla transacción";
                    }
                }
                else
                {
                    if (diccionario.TryGetValue("estado", out var estado))
                    {
                        return "Llamada finalizada\n" + estado;
                    }
                    else { return "Llamada Finalizada"; }
                }
            }
            catch (JsonException jsonEx)
            {
                // Error al deserializar el JSON
                return "Error al procesar la respuesta (JSON inválido):\n" + jsonEx.Message;
            }
            catch (Exception ex)
            {
                // Cualquier otro error inesperado
                return "Ocurrió un error inesperado:\n" + ex.Message;
            }
        }

        #endregion

        public String SegundosMaximos(string hhmmss)
        {
            if (hhmmss == null || hhmmss.Length != 6)
                throw new ArgumentException("El formato debe ser exactamente 6 dígitos: HHMMSS");

            int horas = int.Parse(hhmmss.Substring(0, 2));
            int minutos = int.Parse(hhmmss.Substring(2, 2));
            int segundos = int.Parse(hhmmss.Substring(4, 2));

            return (horas * 3600 + minutos * 60 + segundos).ToString();
        }

    }
}

