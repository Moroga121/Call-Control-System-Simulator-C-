using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capa_Negocio;

namespace Simulador_App
{
    public partial class Frm_Principal : Form
    {


        private Clase_Telefono claseLlamadas = new Clase_Telefono();
        Clase_Cliente obj_cliente = new Clase_Cliente();
        //Se crean diccionarios para los mapeos
        private Dictionary<int, Label> labelDuracion;
        private Dictionary<int, Label> labelEstado;


        //Metodo funcional para actualizar los estados de los telefonos
        private void ActualizarEstadoTelefono(int numeroTelefono, string estado)
        {
            if(InvokeRequired)
            {
                Invoke(new Action(() =>  ActualizarEstadoTelefono(numeroTelefono, estado)));
                return;
            }

            labelEstado[numeroTelefono].Text = estado;
        }
        //Metodo para actualizar la duracion de las llamadas
        private void ActualizarDuracionTelefono(int numeroTelefono, int segundos)
        {
            var lbl = labelDuracion[numeroTelefono];

            if (lbl.InvokeRequired)
            {
                // "Reenvío" de esta llamada al hilo de UI
                lbl.Invoke(new Action(() => ActualizarDuracionTelefono(numeroTelefono, segundos)));
                return;
            }

            lbl.Text = TimeSpan.FromSeconds(segundos).ToString(@"mm\:ss");
        }

        public Frm_Principal()
        {
            InitializeComponent();
            //Mapa de label de duracion
            labelDuracion = new Dictionary<int, Label> {
            { 25099234, lblTimer1 },
            { 50756789, lblTimer2 },
            { 50212345, lblTimer3 },
            { 53456789, lblTimer4 }
              };
            //Mapa label de estado
            labelEstado = new Dictionary<int, Label> {
            { 25099234, lblEstado1 },
            { 50756789, lblEstado2 },
            { 50212345, lblEstado3 },
            { 53456789, lblEstado4 }
              };
            //Se llama a los eventos con los metodos
            claseLlamadas.OnEstadoActualizado += ActualizarEstadoTelefono;

            claseLlamadas.OnDuracionActualizada += ActualizarDuracionTelefono;


        }

        private void Frm_Principal_Load(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCallC1_Click(object sender, EventArgs e)
        {
            

                string estado1 = lblEstado1.Text;
                int numero_destino = 0;
                int numero_cliente = 25099234;

                if (estado1.StartsWith("Recibiendo llamada de \n"))
                {
                    int.TryParse(estado1.Substring("Recibiendo llamada de \n".Length), out numero_destino);
                    claseLlamadas.ContestarLlamada(numero_cliente, numero_destino, claseLlamadas.llamadaSegMax[numero_destino]);
                }
                else
                {
                    obj_cliente.Num_tel = numero_cliente;
                    obj_cliente.IdentificadorTarjeta = 1000000000000000001;
                    obj_cliente.IdentificadorTelefono = 1265093254215423;
                    obj_cliente.Latitud = "9.9281";
                    obj_cliente.Longitud = "-84.0907";


                    if (txtTel1.Text == "#9090")
                    {
                        obj_cliente.TipoTransaccion = "Consulta";
                        string llamada = obj_cliente.RecibirValidacionEmisor();
                        lblEstado1.Text = llamada;
                    }
                    else
                    {
                        if (txtRegion1.Text != "")
                        {
                            obj_cliente.Region = txtRegion1.Text;
                        }
                        else
                        {
                            obj_cliente.Region = "+506";

                        }

                        if (!int.TryParse(txtTel1.Text, out numero_destino))
                        {
                            lblEstado1.Text = "Número de destino inválido.";
                            return;
                        }
                        int numDestino = int.Parse(txtTel1.Text.Trim());

                        obj_cliente.TipoTransaccion = "Llamada";
                        obj_cliente.Num_tel_destino = numDestino;

                        string llamada = obj_cliente.RecibirValidacionEmisor();

                        if (!llamada.StartsWith("OK,"))
                        {
                            lblEstado1.Text = llamada;
                        }
                        else
                        {
                            if (int.TryParse(llamada.Substring("OK,".Length), out int Seg))
                            {
                                claseLlamadas.llamadaSegMax[numero_cliente] = Seg;
                                claseLlamadas.IniciarLlamada(numero_cliente, numero_destino);
                            }
                        }
                    }
                }
            }

        private void btnCallC2_Click(object sender, EventArgs e)
        { 
            string estado1 = lblEstado2.Text;
            int numero_destino = 0;
            int numero_cliente = 50756789;

            if (estado1.StartsWith("Recibiendo llamada de \n"))
            {
                int.TryParse(estado1.Substring("Recibiendo llamada de \n".Length), out numero_destino);
                claseLlamadas.ContestarLlamada(numero_cliente, numero_destino, claseLlamadas.llamadaSegMax[numero_destino]);
            }
            else
            {
                obj_cliente.Num_tel = numero_cliente;
                obj_cliente.IdentificadorTarjeta = 1000000000000000003;
                obj_cliente.IdentificadorTelefono = 1265093254215443;
                obj_cliente.Latitud = "9.9281";
                obj_cliente.Longitud = "-84.0907";

                
                if (txtTel2.Text == "#9090")
                {
                    obj_cliente.TipoTransaccion = "Consulta";
                    string llamada = obj_cliente.RecibirValidacionEmisor();
                    lblEstado2.Text = llamada;
                }
                else
                {
                    if (txtRegion2.Text != "")
                    {
                    obj_cliente.Region = txtRegion2.Text;
                    }
                    else
                    {
                      obj_cliente.Region = "+506";

                    }

                    if (!int.TryParse(txtTel2.Text, out numero_destino))
                    {
                        lblEstado2.Text = "Número de destino inválido.";
                        return;
                    }
                    int numDestino = int.Parse(txtTel2.Text.Trim());

                    obj_cliente.TipoTransaccion = "Llamada";
                    obj_cliente.Num_tel_destino = numDestino;

                    string llamada = obj_cliente.RecibirValidacionEmisor();

                    if (!llamada.StartsWith("OK,"))
                    {
                        lblEstado2.Text = llamada;
                    }
                    else
                    {
                        if (int.TryParse(llamada.Substring("OK,".Length), out int Seg))
                        {
                            claseLlamadas.llamadaSegMax[numero_cliente] = Seg;
                            claseLlamadas.IniciarLlamada(numero_cliente, numero_destino);
                        }
                    }
                }
            }


        }


        private void label2_Click(object sender, EventArgs e)
        {

        }
        //btn colgar 2
        private void button3_Click(object sender, EventArgs e)
        {
            string estado2 = lblEstado2.Text;  

            int telefono1 = 50756789; 
            int telefono2 = 0;        

            // Ejemplo para extraer el teléfono al que se está llamando
            if (estado2.StartsWith("En llamada con: \n"))
            {
                int.TryParse(estado2.Substring("En llamada con: \n".Length), out telefono2);
                string respuesta = obj_cliente.Enviar(true, claseLlamadas.llamadaDuracion[telefono2]);

                claseLlamadas.FinalizarLlamada(telefono1, telefono2);


            }
            if (estado2.StartsWith("Recibiendo llamada de \n"))
            {
                int.TryParse(estado2.Substring("Recibiendo llamada de \n".Length), out telefono2);
                string respuesta = obj_cliente.Enviar(true, claseLlamadas.llamadaDuracion[telefono2]);

                claseLlamadas.FinalizarLlamada(telefono1, telefono2);


            }
            else
            {
                ActualizarEstadoTelefono(telefono1, "");
            }


        }

        private void btnColgarC1_Click(object sender, EventArgs e)
        {
            string estado1 = lblEstado1.Text;

            int telefono1 = 25099234;
            int telefono2 = 0;

            // Ejemplo para extraer el teléfono al que se está llamando
            if (estado1.StartsWith("En llamada con: \n"))
            {
                int.TryParse(estado1.Substring("En llamada con: \n".Length), out telefono2);

                string respuesta = obj_cliente.Enviar(true, claseLlamadas.llamadaDuracion[telefono2]);

                claseLlamadas.FinalizarLlamada(telefono1, telefono2);

            }
            if (estado1.StartsWith("Recibiendo llamada de \n"))

            {
                int.TryParse(estado1.Substring("Recibiendo llamada de \n".Length), out telefono2);

                string respuesta = obj_cliente.Enviar(true, claseLlamadas.llamadaDuracion[telefono2]);

                claseLlamadas.FinalizarLlamada(telefono1, telefono2);


            }
            else
            {
                ActualizarEstadoTelefono(telefono1, "");
            }

        }

        private void btnColgarC4_Click(object sender, EventArgs e)
        {
            string estado4 = lblEstado4.Text;

            int telefono1 = 53456789;
            int telefono2 = 0;

            // Ejemplo para extraer el teléfono al que se está llamando
            if (estado4.StartsWith("En llamada con: \n"))
            {
                int.TryParse(estado4.Substring("En llamada con: \n".Length), out telefono2);

                string respuesta = obj_cliente.Enviar(true, claseLlamadas.llamadaDuracion[telefono2]);

                claseLlamadas.FinalizarLlamada(telefono1, telefono2);

            }
            if (estado4.StartsWith("Recibiendo llamada de \n"))
            {
                int.TryParse(estado4.Substring("Recibiendo llamada de \n".Length), out telefono2);

                string respuesta = obj_cliente.Enviar(true, claseLlamadas.llamadaDuracion[telefono2]);

                claseLlamadas.FinalizarLlamada(telefono1, telefono2);


            }
            else
            {
                ActualizarEstadoTelefono(telefono1, "");
            }
        }

        private void btnCallC4_Click(object sender, EventArgs e)
        {

                string estado4 = lblEstado4.Text;
                int numero_destino = 0;
                int numero_cliente = 53456789;

                if (estado4.StartsWith("Recibiendo llamada de \n"))
                {
                    int.TryParse(estado4.Substring("Recibiendo llamada de \n".Length), out numero_destino);
                    claseLlamadas.ContestarLlamada(numero_cliente, numero_destino, claseLlamadas.llamadaSegMax[numero_destino]);
                }
                else
                {
                    obj_cliente.Num_tel = numero_cliente;
                    obj_cliente.IdentificadorTarjeta = 1000000000000000004;
                    obj_cliente.IdentificadorTelefono = 1265093254215453;
                    obj_cliente.Latitud = "4.5709";
                    obj_cliente.Longitud = "-74.2973";
          

                    if (txtTel4.Text == "#9090")
                    {
                        obj_cliente.TipoTransaccion = "Consulta";
                        string llamada = obj_cliente.RecibirValidacionEmisor();
                        lblEstado4.Text = llamada;
                    }
                    else
                    {
                        if (txtRegion4.Text != "")
                        {
                            obj_cliente.Region = txtRegion4.Text;
                        }
                        else
                        {
                            obj_cliente.Region = "+506";

                        }

                        if (!int.TryParse(txtTel4.Text, out numero_destino))
                        {
                            lblEstado4.Text = "Número de destino inválido.";
                            return;
                        }
                        int numDestino = int.Parse(txtTel4.Text.Trim());

                        obj_cliente.TipoTransaccion = "Llamada";
                        obj_cliente.Num_tel_destino = numDestino;

                        string llamada = obj_cliente.RecibirValidacionEmisor();

                        if (!llamada.StartsWith("OK,"))
                        {
                            lblEstado4.Text = llamada;
                        }
                        else
                        {
                            if (int.TryParse(llamada.Substring("OK,".Length), out int Seg))
                            {
                                claseLlamadas.llamadaSegMax[numero_cliente] = Seg;
                                claseLlamadas.IniciarLlamada(numero_cliente, numero_destino);
                            }
                        }
                    }
                }
            }

        private void btnCallC3_Click(object sender, EventArgs e)
        {
            
                string estado3 = lblEstado3.Text;
                int numero_destino = 0;
                int numero_cliente = 50212345;

                if (estado3.StartsWith("Recibiendo llamada de \n"))
                {
                    int.TryParse(estado3.Substring("Recibiendo llamada de \n".Length), out numero_destino);
                    claseLlamadas.ContestarLlamada(numero_cliente, numero_destino, claseLlamadas.llamadaSegMax[numero_destino]);
                }
                else
                {
                    obj_cliente.Num_tel = numero_cliente;
                    obj_cliente.IdentificadorTarjeta = 1000000000000000002;
                    obj_cliente.IdentificadorTelefono = 1265093254215433;
                    obj_cliente.Latitud = "9.9281";
                    obj_cliente.Longitud = "-84.0907";


                    if (txtTel3.Text == "#9090")
                    {
                        obj_cliente.TipoTransaccion = "Consulta";
                        string llamada = obj_cliente.RecibirValidacionEmisor();
                        lblEstado3.Text = llamada;
                    }
                    else
                    {
                        if (txtRegion3.Text != "")
                        {
                            obj_cliente.Region = txtRegion3.Text;
                        }
                        else
                        {
                            obj_cliente.Region = "+506";

                        }

                        if (!int.TryParse(txtTel3.Text, out numero_destino))
                        {
                            lblEstado3.Text = "Número de destino inválido.";
                            return;
                        }
                        int numDestino = int.Parse(txtTel3.Text.Trim());

                        obj_cliente.TipoTransaccion = "Llamada";
                        obj_cliente.Num_tel_destino = numDestino;

                        string llamada = obj_cliente.RecibirValidacionEmisor();

                        if (!llamada.StartsWith("OK,"))
                        {
                            lblEstado3.Text = llamada;
                        }
                        else
                        {
                            if (int.TryParse(llamada.Substring("OK,".Length), out int Seg))
                            {
                                claseLlamadas.llamadaSegMax[numero_cliente] = Seg;
                                claseLlamadas.IniciarLlamada(numero_cliente, numero_destino);
                            }
                        }
                    }
                }
            }

        private void btnColgarC3_Click(object sender, EventArgs e)
        {
            string estado3 = lblEstado3.Text;

            int telefono1 = 50212345;
            int telefono2 = 0;

            // Ejemplo para extraer el teléfono al que se está llamando
            if (estado3.StartsWith("En llamada con: \n"))
            {
                int.TryParse(estado3.Substring("En llamada con: \n".Length), out telefono2);

                string respuesta = obj_cliente.Enviar(true, claseLlamadas.llamadaDuracion[telefono2]);

                claseLlamadas.FinalizarLlamada(telefono1, telefono2);

            }
            if (estado3.StartsWith("Recibiendo llamada de \n"))
            {
                int.TryParse(estado3.Substring("Recibiendo llamada de \n".Length), out telefono2);

                string respuesta = obj_cliente.Enviar(true, claseLlamadas.llamadaDuracion[telefono2]);

                claseLlamadas.FinalizarLlamada(telefono1, telefono2);


            }
            else
            {
                ActualizarEstadoTelefono(telefono1, "");
            }
        }

        private void pnlTel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlPT4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlPT3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlPT1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTitulo4_Click(object sender, EventArgs e)
        {

        }
    }
    }
    

