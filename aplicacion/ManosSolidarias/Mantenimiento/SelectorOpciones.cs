using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class SelectorOpciones : Panel
    {
        private readonly List<BotonRedondo> botones = new List<BotonRedondo>();
        private string valor;

        public event EventHandler Cambio;

        public SelectorOpciones(string[] opciones, int ancho)
        {
            BackColor = Color.White;
            Size = new Size(ancho, 44);

            int separacion = 10;
            int anchoBoton = (ancho - separacion * (opciones.Length - 1)) / opciones.Length;
            for (int i = 0; i < opciones.Length; i++)
            {
                string opcion = opciones[i];
                BotonRedondo boton = new BotonRedondo();
                boton.Text = opcion;
                boton.Font = Tema.FuenteNegrita;
                boton.Size = new Size(anchoBoton, 44);
                boton.Location = new Point(i * (anchoBoton + separacion), 0);
                boton.Click += delegate { Valor = opcion; };
                botones.Add(boton);
                Controls.Add(boton);
            }
        }

        public string Valor
        {
            get { return valor; }
            set
            {
                if (value == valor)
                {
                    return;
                }
                valor = value;
                foreach (BotonRedondo boton in botones)
                {
                    boton.EsPrincipal = boton.Text == valor;
                    boton.Invalidate();
                }
                if (Cambio != null)
                {
                    Cambio(this, EventArgs.Empty);
                }
            }
        }
    }
}
