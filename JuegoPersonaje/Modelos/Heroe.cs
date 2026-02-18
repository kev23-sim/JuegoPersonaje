using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace JuegoPersonaje.Modelos
{
    internal class Heroe:Personaje
    {
        public override Image skin { get; set; }
        public Heroe(string nombre, int vida) : base(nombre,vida)
        {
            skin = Properties.Resources.mario;
        }

        public override void Atacar(Personaje objetivo)
        {
            Console.WriteLine($"El heroe con nombre {Nombre} esta atacando a {objetivo.Nombre}");
            objetivo.RecibirDanio(10);
            base.RecibirDanio(10);
        }

        public override void RecibirDanio( int danio)
        {
            Console.WriteLine($"El heroe con nombre {Nombre} recibió daño de {danio}");
        }

        

    }
}
