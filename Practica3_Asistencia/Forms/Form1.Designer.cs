namespace Practica3_Asistencia
{
    partial class frmAlumnos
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
            btnRegistro = new Button();
            btnBusqueda = new Button();
            btnAsistencia = new Button();
            SuspendLayout();
            // 
            // btnRegistro
            // 
            btnRegistro.Location = new Point(64, 341);
            btnRegistro.Name = "btnRegistro";
            btnRegistro.Size = new Size(94, 29);
            btnRegistro.TabIndex = 0;
            btnRegistro.Text = "Registro";
            btnRegistro.UseVisualStyleBackColor = true;
            btnRegistro.Click += btnRegistro_Click;
            // 
            // btnBusqueda
            // 
            btnBusqueda.Location = new Point(332, 341);
            btnBusqueda.Name = "btnBusqueda";
            btnBusqueda.Size = new Size(94, 29);
            btnBusqueda.TabIndex = 1;
            btnBusqueda.Text = "Busqueda";
            btnBusqueda.UseVisualStyleBackColor = true;
            btnBusqueda.Click += btnBusqueda_Click;
            // 
            // btnAsistencia
            // 
            btnAsistencia.Location = new Point(574, 343);
            btnAsistencia.Name = "btnAsistencia";
            btnAsistencia.Size = new Size(94, 29);
            btnAsistencia.TabIndex = 2;
            btnAsistencia.Text = "Asistencia";
            btnAsistencia.UseVisualStyleBackColor = true;
            btnAsistencia.Click += btnAsistencia_Click;
            // 
            // frmAlumnos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAsistencia);
            Controls.Add(btnBusqueda);
            Controls.Add(btnRegistro);
            Name = "frmAlumnos";
            Text = "Alumnos";
            ResumeLayout(false);
        }

        #endregion

        private Button btnRegistro;
        private Button btnBusqueda;
        private Button btnAsistencia;
    }
}
