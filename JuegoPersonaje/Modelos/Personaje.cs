using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JuegoPersonaje.Modelos
{
    internal abstract class Personaje
    {
        //atributos
        public string Nombre { get; set; } 
        public int Vida { get; set; }

        public abstract Image skin {  get; set; } 


        public Personaje(string Nombre, int Vida)
        {
            this.Nombre = Nombre;
            this.Vida = Vida;
        }//constructor
        public abstract void Atacar(Personaje objetivo);

        public virtual void RecibirDanio(int danio)
        {
            Vida -= danio;
            Console.WriteLine($"El personaje {Nombre} recibió daño de {danio}");
        }

        public string MostrarInformacion()
        {
            return $"Nombre: {Nombre}, Vida: {Vida}";
        }

    }
}
