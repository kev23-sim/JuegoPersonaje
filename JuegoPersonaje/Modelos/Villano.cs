using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoPersonaje.Modelos
{
    internal class Villano : Personaje
    {
        public override Image skin { get; set; }

        public Villano(string nombre, int vida) : base(nombre,vida) { 
        
        }
        public override void Atacar(Personaje objetivo)
        {
            Console.WriteLine($"El villano con nombre {Nombre} esta atacando");
        }//atacar
    }//fin de la clase
}//fin del namespace
