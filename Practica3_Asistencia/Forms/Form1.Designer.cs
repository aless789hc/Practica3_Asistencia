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
            label1 = new Label();
            SuspendLayout();
            // 
            // btnRegistro
            // 
            btnRegistro.BackColor = Color.FromArgb(247, 209, 62);
            btnRegistro.Font = new Font("Candara", 12F);
            btnRegistro.Location = new Point(17, 66);
            btnRegistro.Name = "btnRegistro";
            btnRegistro.Size = new Size(104, 35);
            btnRegistro.TabIndex = 0;
            btnRegistro.Text = "Registro";
            btnRegistro.UseVisualStyleBackColor = false;
            btnRegistro.Click += btnRegistro_Click;
            // 
            // btnBusqueda
            // 
            btnBusqueda.BackColor = Color.FromArgb(154, 214, 73);
            btnBusqueda.Font = new Font("Candara", 12F);
            btnBusqueda.Location = new Point(158, 66);
            btnBusqueda.Name = "btnBusqueda";
            btnBusqueda.Size = new Size(104, 35);
            btnBusqueda.TabIndex = 1;
            btnBusqueda.Text = "Busqueda";
            btnBusqueda.UseVisualStyleBackColor = false;
            btnBusqueda.Click += btnBusqueda_Click;
            // 
            // btnAsistencia
            // 
            btnAsistencia.BackColor = Color.FromArgb(67, 173, 224);
            btnAsistencia.Font = new Font("Candara", 12F);
            btnAsistencia.Location = new Point(292, 66);
            btnAsistencia.Name = "btnAsistencia";
            btnAsistencia.Size = new Size(104, 35);
            btnAsistencia.TabIndex = 2;
            btnAsistencia.Text = "Asistencia";
            btnAsistencia.UseVisualStyleBackColor = false;
            btnAsistencia.Click += btnAsistencia_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cascadia Code", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(112, 9);
            label1.Name = "label1";
            label1.Size = new Size(208, 30);
            label1.TabIndex = 3;
            label1.Text = "Menu de Alumnos";
            // 
            // frmAlumnos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(441, 126);
            Controls.Add(label1);
            Controls.Add(btnAsistencia);
            Controls.Add(btnBusqueda);
            Controls.Add(btnRegistro);
            Name = "frmAlumnos";
            Text = "Alumnos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegistro;
        private Button btnBusqueda;
        private Button btnAsistencia;
        private Label label1;
    }
}
