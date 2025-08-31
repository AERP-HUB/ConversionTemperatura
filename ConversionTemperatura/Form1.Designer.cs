namespace ConversionTemperatura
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
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lbFah = new System.Windows.Forms.Label();
            this.lbKel = new System.Windows.Forms.Label();
            this.lbCel = new System.Windows.Forms.Label();
            this.tbCelcius = new System.Windows.Forms.TextBox();
            this.tbFahrenheit = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.lbTemp = new System.Windows.Forms.Label();
            this.tbKelvin = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.Color.DarkGreen;
            this.btnCalcular.ForeColor = System.Drawing.Color.Bisque;
            this.btnCalcular.Location = new System.Drawing.Point(259, 302);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(114, 54);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnClear
            // 
            this.btnClear.ForeColor = System.Drawing.Color.Crimson;
            this.btnClear.Location = new System.Drawing.Point(466, 302);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(122, 54);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Limpiar";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // lbFah
            // 
            this.lbFah.AutoSize = true;
            this.lbFah.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lbFah.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.lbFah.Location = new System.Drawing.Point(178, 132);
            this.lbFah.Name = "lbFah";
            this.lbFah.Size = new System.Drawing.Size(70, 16);
            this.lbFah.TabIndex = 2;
            this.lbFah.Text = "Fahrenheit";
            this.lbFah.Click += new System.EventHandler(this.label1_Click);
            // 
            // lbKel
            // 
            this.lbKel.AutoSize = true;
            this.lbKel.BackColor = System.Drawing.Color.DarkBlue;
            this.lbKel.ForeColor = System.Drawing.Color.Cornsilk;
            this.lbKel.Location = new System.Drawing.Point(178, 180);
            this.lbKel.Name = "lbKel";
            this.lbKel.Size = new System.Drawing.Size(42, 16);
            this.lbKel.TabIndex = 3;
            this.lbKel.Text = "kelvin";
            // 
            // lbCel
            // 
            this.lbCel.AutoSize = true;
            this.lbCel.BackColor = System.Drawing.Color.Crimson;
            this.lbCel.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.lbCel.Location = new System.Drawing.Point(178, 83);
            this.lbCel.Name = "lbCel";
            this.lbCel.Size = new System.Drawing.Size(51, 16);
            this.lbCel.TabIndex = 4;
            this.lbCel.Text = "Celcius";
            // 
            // tbCelcius
            // 
            this.tbCelcius.Location = new System.Drawing.Point(340, 77);
            this.tbCelcius.Name = "tbCelcius";
            this.tbCelcius.Size = new System.Drawing.Size(100, 22);
            this.tbCelcius.TabIndex = 5;
            // 
            // tbFahrenheit
            // 
            this.tbFahrenheit.Location = new System.Drawing.Point(340, 126);
            this.tbFahrenheit.Name = "tbFahrenheit";
            this.tbFahrenheit.Size = new System.Drawing.Size(100, 22);
            this.tbFahrenheit.TabIndex = 6;
            this.tbFahrenheit.TextChanged += new System.EventHandler(this.tbCelcius_TextChanged);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(0, -24);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 22);
            this.textBox3.TabIndex = 7;
            // 
            // lbTemp
            // 
            this.lbTemp.AutoSize = true;
            this.lbTemp.Location = new System.Drawing.Point(355, 21);
            this.lbTemp.Name = "lbTemp";
            this.lbTemp.Size = new System.Drawing.Size(85, 16);
            this.lbTemp.TabIndex = 8;
            this.lbTemp.Text = "Temperatura";
            this.lbTemp.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lbTemp.Click += new System.EventHandler(this.label4_Click);
            // 
            // tbKelvin
            // 
            this.tbKelvin.Location = new System.Drawing.Point(342, 180);
            this.tbKelvin.Name = "tbKelvin";
            this.tbKelvin.Size = new System.Drawing.Size(98, 22);
            this.tbKelvin.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GhostWhite;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tbKelvin);
            this.Controls.Add(this.lbTemp);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.tbFahrenheit);
            this.Controls.Add(this.tbCelcius);
            this.Controls.Add(this.lbCel);
            this.Controls.Add(this.lbKel);
            this.Controls.Add(this.lbFah);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCalcular);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lbFah;
        private System.Windows.Forms.Label lbKel;
        private System.Windows.Forms.Label lbCel;
        private System.Windows.Forms.TextBox tbCelcius;
        private System.Windows.Forms.TextBox tbFahrenheit;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label lbTemp;
        private System.Windows.Forms.TextBox tbKelvin;
    }
}

