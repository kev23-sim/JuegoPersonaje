using JuegoPersonaje.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JuegoPersonaje
{
    public partial class Form1 : Form
    {
        Personaje heroe1 = new Heroe("Mario Bros", 100);
        Personaje villano1 = new Villano("Bowser", 90);
        int moverX = 10;
        public Form1()
        {
            InitializeComponent();
            RenderizarPantalla();
            var ubicacionMarioY = image_mario.Location.Y;
            var ubicacionMarioX = image_mario.Location.X;
            

            MessageBox.Show("ubicación x: " + ubicacionMarioX + " " + "ubicación y: " + ubicacionMarioY);
            image_mario.Location = new Point(10, 30);

        }//fin del constructor
        public void RenderizarPantalla()
        {
            image_mario.Image = heroe1.skin;
            image_mario.SizeMode = PictureBoxSizeMode.StretchImage;
        }//renderizar

        private void btn_correr_Click(object sender, EventArgs e)
        {
            moverX += 3;
            image_mario.Location = new Point(moverX, 30);

        }//btn_correr


        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            moverX += 3;
            image_mario.Location = new Point(moverX, 30);

        }
    }//fin de la clase
}//fin del namespace
