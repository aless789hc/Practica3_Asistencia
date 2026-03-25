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
            ((System.ComponentModel.ISupportInitialize)nmuPromedio).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(228, 186);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 0;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(63, 253);
            label2.Name = "label2";
            label2.Size = new Size(120, 20);
            label2.TabIndex = 1;
            label2.Text = "Apellido Paterno";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(335, 253);
            label3.Name = "label3";
            label3.Size = new Size(126, 20);
            label3.TabIndex = 2;
            label3.Text = "Apellido Materno";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(221, 111);
            label4.Name = "label4";
            label4.Size = new Size(71, 20);
            label4.TabIndex = 3;
            label4.Text = "Matrícula";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(238, 374);
            label5.Name = "label5";
            label5.Size = new Size(54, 20);
            label5.TabIndex = 4;
            label5.Text = "Correo";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(109, 496);
            label6.Name = "label6";
            label6.Size = new Size(74, 20);
            label6.TabIndex = 5;
            label6.Text = "Promedio";
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(193, 145);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(125, 27);
            txtMatricula.TabIndex = 6;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(153, 209);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(224, 27);
            txtNombre.TabIndex = 7;
            // 
            // txtApePat
            // 
            txtApePat.Location = new Point(12, 287);
            txtApePat.Name = "txtApePat";
            txtApePat.Size = new Size(217, 27);
            txtApePat.TabIndex = 8;
            // 
            // txtApeMat
            // 
            txtApeMat.Location = new Point(290, 287);
            txtApeMat.Name = "txtApeMat";
            txtApeMat.Size = new Size(223, 27);
            txtApeMat.TabIndex = 9;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(88, 410);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(379, 27);
            txtCorreo.TabIndex = 10;
            // 
            // nmuPromedio
            // 
            nmuPromedio.DecimalPlaces = 2;
            nmuPromedio.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            nmuPromedio.Location = new Point(207, 494);
            nmuPromedio.Name = "nmuPromedio";
            nmuPromedio.Size = new Size(85, 27);
            nmuPromedio.TabIndex = 11;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(429, 518);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // frmRegistro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(550, 569);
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
            Text = "frmRegistro";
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
    }
}