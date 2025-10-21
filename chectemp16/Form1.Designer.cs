namespace chectemp16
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
            this.LBlimite = new System.Windows.Forms.Label();
            this.LBconexion = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.LBtemperatura = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tblimite = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // LBlimite
            // 
            this.LBlimite.AutoSize = true;
            this.LBlimite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.LBlimite.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBlimite.Location = new System.Drawing.Point(71, 9);
            this.LBlimite.Name = "LBlimite";
            this.LBlimite.Size = new System.Drawing.Size(292, 29);
            this.LBlimite.TabIndex = 0;
            this.LBlimite.Text = "Limite de Temperatura: ";
            // 
            // LBconexion
            // 
            this.LBconexion.AutoSize = true;
            this.LBconexion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.LBconexion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBconexion.Location = new System.Drawing.Point(108, 252);
            this.LBconexion.Name = "LBconexion";
            this.LBconexion.Size = new System.Drawing.Size(142, 25);
            this.LBconexion.TabIndex = 1;
            this.LBconexion.Text = "Sin Conexión";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(111, 326);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(109, 41);
            this.button1.TabIndex = 2;
            this.button1.Text = "Conectar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Red;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(257, 326);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(133, 41);
            this.button2.TabIndex = 3;
            this.button2.Text = "Desconectar";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // LBtemperatura
            // 
            this.LBtemperatura.AutoSize = true;
            this.LBtemperatura.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.LBtemperatura.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBtemperatura.Location = new System.Drawing.Point(424, 115);
            this.LBtemperatura.Name = "LBtemperatura";
            this.LBtemperatura.Size = new System.Drawing.Size(135, 25);
            this.LBtemperatura.TabIndex = 4;
            this.LBtemperatura.Text = "Temperatura";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Silver;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(435, 140);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 38);
            this.label4.TabIndex = 5;
            this.label4.Text = "31.80";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // tblimite
            // 
            this.tblimite.Location = new System.Drawing.Point(76, 57);
            this.tblimite.Name = "tblimite";
            this.tblimite.Size = new System.Drawing.Size(259, 22);
            this.tblimite.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.BackgroundImage = global::chectemp16.Properties.Resources.wallhaven_zp88dj;
            this.ClientSize = new System.Drawing.Size(589, 450);
            this.Controls.Add(this.tblimite);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.LBtemperatura);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.LBconexion);
            this.Controls.Add(this.LBlimite);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LBlimite;
        private System.Windows.Forms.Label LBconexion;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label LBtemperatura;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tblimite;
    }
}

