namespace barcos_prot_2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            MostrarContenedores = new Button();
            FalsaPantalla = new TextBox();
            MostrarContenedoresPeso = new Button();
            ActivarContenedoresSeguridad = new Button();
            ActivarContenedoresTemperatura = new Button();
            MostrarContenedoresOrdenados = new Button();
            MostrarColaDeCamiones = new Button();
            MostrarPilaContenedoresConMaximoPeso = new Button();
            DescargarContenedoresConMaximoPesoPila = new Button();
            MostrarContenedoresDeLaColaDeCamionesConPeso = new Button();
            QuitarCamionDeLaCola = new Button();
            Salir = new Button();
            SuspendLayout();
            // 
            // MostrarContenedores
            // 
            MostrarContenedores.Location = new Point(12, 12);
            MostrarContenedores.Name = "MostrarContenedores";
            MostrarContenedores.Size = new Size(378, 23);
            MostrarContenedores.TabIndex = 0;
            MostrarContenedores.Text = "1. Mostrar Contenedores";
            MostrarContenedores.UseVisualStyleBackColor = true;
            MostrarContenedores.Click += MostrarContenedores_Click;
            // 
            // FalsaPantalla
            // 
            FalsaPantalla.BackColor = SystemColors.InfoText;
            FalsaPantalla.ForeColor = SystemColors.Window;
            FalsaPantalla.Location = new Point(396, 12);
            FalsaPantalla.Multiline = true;
            FalsaPantalla.Name = "FalsaPantalla";
            FalsaPantalla.Size = new Size(392, 313);
            FalsaPantalla.TabIndex = 1;
            FalsaPantalla.TextChanged += FalsaPantalla_TextChanged;
            // 
            // MostrarContenedoresPeso
            // 
            MostrarContenedoresPeso.Location = new Point(12, 41);
            MostrarContenedoresPeso.Name = "MostrarContenedoresPeso";
            MostrarContenedoresPeso.Size = new Size(378, 23);
            MostrarContenedoresPeso.TabIndex = 2;
            MostrarContenedoresPeso.Text = "2. Mostrar Contenedores Peso";
            MostrarContenedoresPeso.UseVisualStyleBackColor = true;
            MostrarContenedoresPeso.Click += MostrarContenedoresPeso_Click;
            // 
            // ActivarContenedoresSeguridad
            // 
            ActivarContenedoresSeguridad.Location = new Point(12, 70);
            ActivarContenedoresSeguridad.Name = "ActivarContenedoresSeguridad";
            ActivarContenedoresSeguridad.Size = new Size(378, 23);
            ActivarContenedoresSeguridad.TabIndex = 3;
            ActivarContenedoresSeguridad.Text = "3. Activar Seguridad";
            ActivarContenedoresSeguridad.UseVisualStyleBackColor = true;
            ActivarContenedoresSeguridad.Click += ActivarContenedoresSeguridad_Click;
            // 
            // ActivarContenedoresTemperatura
            // 
            ActivarContenedoresTemperatura.Location = new Point(12, 99);
            ActivarContenedoresTemperatura.Name = "ActivarContenedoresTemperatura";
            ActivarContenedoresTemperatura.Size = new Size(378, 23);
            ActivarContenedoresTemperatura.TabIndex = 4;
            ActivarContenedoresTemperatura.Text = "4. Activar Temperatura 7 grados";
            ActivarContenedoresTemperatura.UseVisualStyleBackColor = true;
            ActivarContenedoresTemperatura.Click += ActivarContenedoresTemperatura_Click;
            // 
            // MostrarContenedoresOrdenados
            // 
            MostrarContenedoresOrdenados.Location = new Point(12, 128);
            MostrarContenedoresOrdenados.Name = "MostrarContenedoresOrdenados";
            MostrarContenedoresOrdenados.Size = new Size(378, 23);
            MostrarContenedoresOrdenados.TabIndex = 5;
            MostrarContenedoresOrdenados.Text = "5. Mostrar Contenedores Ordenados Peso Pila";
            MostrarContenedoresOrdenados.UseVisualStyleBackColor = true;
            MostrarContenedoresOrdenados.Click += MostrarContenedoresOrdenados_Click;
            // 
            // MostrarColaDeCamiones
            // 
            MostrarColaDeCamiones.Location = new Point(12, 157);
            MostrarColaDeCamiones.Name = "MostrarColaDeCamiones";
            MostrarColaDeCamiones.Size = new Size(378, 23);
            MostrarColaDeCamiones.TabIndex = 6;
            MostrarColaDeCamiones.Text = "6. Mostrar Cola Camiones";
            MostrarColaDeCamiones.UseVisualStyleBackColor = true;
            MostrarColaDeCamiones.Click += MostrarColaDeCamiones_Click;
            // 
            // MostrarPilaContenedoresConMaximoPeso
            // 
            MostrarPilaContenedoresConMaximoPeso.Location = new Point(12, 186);
            MostrarPilaContenedoresConMaximoPeso.Name = "MostrarPilaContenedoresConMaximoPeso";
            MostrarPilaContenedoresConMaximoPeso.Size = new Size(378, 23);
            MostrarPilaContenedoresConMaximoPeso.TabIndex = 7;
            MostrarPilaContenedoresConMaximoPeso.Text = "7. Mostrar Pila de Contenedores Maxima";
            MostrarPilaContenedoresConMaximoPeso.UseVisualStyleBackColor = true;
            MostrarPilaContenedoresConMaximoPeso.Click += MostrarPilaContenedoresConMaximoPeso_Click;
            // 
            // DescargarContenedoresConMaximoPesoPila
            // 
            DescargarContenedoresConMaximoPesoPila.Location = new Point(12, 215);
            DescargarContenedoresConMaximoPesoPila.Name = "DescargarContenedoresConMaximoPesoPila";
            DescargarContenedoresConMaximoPesoPila.Size = new Size(378, 23);
            DescargarContenedoresConMaximoPesoPila.TabIndex = 8;
            DescargarContenedoresConMaximoPesoPila.Text = "8. Descargar Contenedores al primer Camión";
            DescargarContenedoresConMaximoPesoPila.UseVisualStyleBackColor = true;
            DescargarContenedoresConMaximoPesoPila.Click += DescargarContenedoresConMaximoPesoPila_Click;
            // 
            // MostrarContenedoresDeLaColaDeCamionesConPeso
            // 
            MostrarContenedoresDeLaColaDeCamionesConPeso.Location = new Point(12, 244);
            MostrarContenedoresDeLaColaDeCamionesConPeso.Name = "MostrarContenedoresDeLaColaDeCamionesConPeso";
            MostrarContenedoresDeLaColaDeCamionesConPeso.Size = new Size(378, 23);
            MostrarContenedoresDeLaColaDeCamionesConPeso.TabIndex = 9;
            MostrarContenedoresDeLaColaDeCamionesConPeso.Text = "9. Mostrar Cola Camiones con contenedores";
            MostrarContenedoresDeLaColaDeCamionesConPeso.UseVisualStyleBackColor = true;
            MostrarContenedoresDeLaColaDeCamionesConPeso.Click += MostrarContenedoresDeLaColaDeCamionesConPeso_Click;
            // 
            // QuitarCamionDeLaCola
            // 
            QuitarCamionDeLaCola.Location = new Point(12, 273);
            QuitarCamionDeLaCola.Name = "QuitarCamionDeLaCola";
            QuitarCamionDeLaCola.Size = new Size(378, 23);
            QuitarCamionDeLaCola.TabIndex = 10;
            QuitarCamionDeLaCola.Text = "10. Sacar camion de cola";
            QuitarCamionDeLaCola.UseVisualStyleBackColor = true;
            QuitarCamionDeLaCola.Click += QuitarCamionDeLaCola_Click;
            // 
            // Salir
            // 
            Salir.Location = new Point(12, 302);
            Salir.Name = "Salir";
            Salir.Size = new Size(378, 23);
            Salir.TabIndex = 11;
            Salir.Text = "11. Salir";
            Salir.UseVisualStyleBackColor = true;
            Salir.Click += Salir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 0, 192);
            ClientSize = new Size(800, 335);
            Controls.Add(Salir);
            Controls.Add(QuitarCamionDeLaCola);
            Controls.Add(MostrarContenedoresDeLaColaDeCamionesConPeso);
            Controls.Add(DescargarContenedoresConMaximoPesoPila);
            Controls.Add(MostrarPilaContenedoresConMaximoPeso);
            Controls.Add(MostrarColaDeCamiones);
            Controls.Add(MostrarContenedoresOrdenados);
            Controls.Add(ActivarContenedoresTemperatura);
            Controls.Add(ActivarContenedoresSeguridad);
            Controls.Add(MostrarContenedoresPeso);
            Controls.Add(FalsaPantalla);
            Controls.Add(MostrarContenedores);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button MostrarContenedores;
        private TextBox FalsaPantalla;
        private Button MostrarContenedoresPeso;
        private Button ActivarContenedoresSeguridad;
        private Button ActivarContenedoresTemperatura;
        private Button MostrarContenedoresOrdenados;
        private Button MostrarColaDeCamiones;
        private Button MostrarPilaContenedoresConMaximoPeso;
        private Button DescargarContenedoresConMaximoPesoPila;
        private Button MostrarContenedoresDeLaColaDeCamionesConPeso;
        private Button QuitarCamionDeLaCola;
        private Button Salir;
    }
}
