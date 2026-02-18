namespace JuegoPersonaje
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.image_mario = new System.Windows.Forms.PictureBox();
            this.btn_correr = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.image_mario)).BeginInit();
            this.SuspendLayout();
            // 
            // image_mario
            // 
            this.image_mario.Location = new System.Drawing.Point(290, 137);
            this.image_mario.Name = "image_mario";
            this.image_mario.Size = new System.Drawing.Size(138, 126);
            this.image_mario.TabIndex = 0;
            this.image_mario.TabStop = false;
            // 
            // btn_correr
            // 
            this.btn_correr.Location = new System.Drawing.Point(316, 368);
            this.btn_correr.Name = "btn_correr";
            this.btn_correr.Size = new System.Drawing.Size(101, 39);
            this.btn_correr.TabIndex = 1;
            this.btn_correr.Text = "Correr";
            this.btn_correr.UseVisualStyleBackColor = true;
            this.btn_correr.Click += new System.EventHandler(this.btn_correr_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(745, 450);
            this.Controls.Add(this.btn_correr);
            this.Controls.Add(this.image_mario);
            this.Name = "Form1";
            this.Text = "Form1";
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);
            ((System.ComponentModel.ISupportInitialize)(this.image_mario)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox image_mario;
        private System.Windows.Forms.Button btn_correr;
    }
}

