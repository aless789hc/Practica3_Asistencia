namespace Practica3_Asistencia.Forms
{
    partial class frmRegistro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtMatricula = new TextBox();
            txtNombre = new TextBox();
            txtApePat = new TextBox();
            txtApeMat = new TextBox();
            txtCorreo = new TextBox();
            nmuPromedio = new NumericUpDown();
            btnGuardar = new Button();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)nmuPromedio).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 250, 213);
            label1.Font = new Font("Cascadia Code", 12F);
            label1.Location = new Point(227, 167);
            label1.Name = "label1";
            label1.Size = new Size(84, 27);
            label1.TabIndex = 0;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(255, 250, 213);
            label2.Font = new Font("Cascadia Code", 12F);
            label2.Location = new Point(34, 250);
            label2.Name = "label2";
            label2.Size = new Size(204, 27);
            label2.TabIndex = 1;
            label2.Text = "Apellido Paterno";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(255, 250, 213);
            label3.Font = new Font("Cascadia Code", 12F);
            label3.Location = new Point(318, 250);
            label3.Name = "label3";
            label3.Size = new Size(204, 27);
            label3.TabIndex = 2;
            label3.Text = "Apellido Materno";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(255, 250, 213);
            label4.Font = new Font("Cascadia Code", 12F);
            label4.Location = new Point(216, 81);
            label4.Name = "label4";
            label4.Size = new Size(120, 27);
            label4.TabIndex = 3;
            label4.Text = "Matrícula";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(255, 250, 213);
            label5.Font = new Font("Cascadia Code", 12F);
            label5.Location = new Point(227, 334);
            label5.Name = "label5";
            label5.Size = new Size(84, 27);
            label5.TabIndex = 4;
            label5.Text = "Correo";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Cascadia Code", 12F);
            label6.Location = new Point(143, 426);
            label6.Name = "label6";
            label6.Size = new Size(108, 27);
            label6.TabIndex = 5;
            label6.Text = "Promedio";
            // 
            // txtMatricula
            // 
            txtMatricula.Font = new Font("Cascadia Code", 12F);
            txtMatricula.Location = new Point(202, 111);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(142, 31);
            txtMatricula.TabIndex = 6;
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Cascadia Code", 12F);
            txtNombre.Location = new Point(154, 197);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(224, 31);
            txtNombre.TabIndex = 7;
            // 
            // txtApePat
            // 
            txtApePat.Font = new Font("Cascadia Code", 12F);
            txtApePat.Location = new Point(21, 284);
            txtApePat.Name = "txtApePat";
            txtApePat.Size = new Size(230, 31);
            txtApePat.TabIndex = 8;
            // 
            // txtApeMat
            // 
            txtApeMat.Font = new Font("Cascadia Code", 12F);
            txtApeMat.Location = new Point(299, 284);
            txtApeMat.Name = "txtApeMat";
            txtApeMat.Size = new Size(233, 31);
            txtApeMat.TabIndex = 9;
            // 
            // txtCorreo
            // 
            txtCorreo.Font = new Font("Cascadia Code", 12F);
            txtCorreo.Location = new Point(87, 364);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(379, 31);
            txtCorreo.TabIndex = 10;
            // 
            // nmuPromedio
            // 
            nmuPromedio.DecimalPlaces = 2;
            nmuPromedio.Font = new Font("Cascadia Code", 12F);
            nmuPromedio.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            nmuPromedio.Location = new Point(299, 424);
            nmuPromedio.Name = "nmuPromedio";
            nmuPromedio.Size = new Size(104, 31);
            nmuPromedio.TabIndex = 11;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(255, 213, 79);
            btnGuardar.Font = new Font("Cascadia Code", 12F);
            btnGuardar.Location = new Point(212, 507);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(124, 50);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.FromArgb(244, 197, 66);
            label7.Font = new Font("Cascadia Code", 12F);
            label7.Location = new Point(164, 18);
            label7.Name = "label7";
            label7.Size = new Size(228, 27);
            label7.TabIndex = 13;
            label7.Text = "Registro de Alumno";
            // 
            // frmRegistro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 255);
            ClientSize = new Size(550, 569);
            Controls.Add(label7);
            Controls.Add(btnGuardar);
            Controls.Add(nmuPromedio);
            Controls.Add(txtCorreo);
            Controls.Add(txtApeMat);
            Controls.Add(txtApePat);
            Controls.Add(txtNombre);
            Controls.Add(txtMatricula);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmRegistro";
            Text = "Registro";
            ((System.ComponentModel.ISupportInitialize)nmuPromedio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtMatricula;
        private TextBox txtNombre;
        private TextBox txtApePat;
        private TextBox txtApeMat;
        private TextBox txtCorreo;
        private NumericUpDown nmuPromedio;
        private Button btnGuardar;
        private Label label7;
    }
}