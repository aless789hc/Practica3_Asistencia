namespace Practica3_Asistencia.Forms
{
    partial class frmHistorial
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
            splitContainer1 = new SplitContainer();
            stsTotal = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            sstTotal = new ToolStripStatusLabel();
            btnRegresar = new Button();
            lblMatricula = new Label();
            label1 = new Label();
            dgvHistorial = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            stsTotal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(stsTotal);
            splitContainer1.Panel1.Controls.Add(btnRegresar);
            splitContainer1.Panel1.Controls.Add(lblMatricula);
            splitContainer1.Panel1.Controls.Add(label1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvHistorial);
            splitContainer1.Size = new Size(472, 517);
            splitContainer1.SplitterDistance = 103;
            splitContainer1.TabIndex = 0;
            // 
            // stsTotal
            // 
            stsTotal.ImageScalingSize = new Size(20, 20);
            stsTotal.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, sstTotal });
            stsTotal.Location = new Point(0, 73);
            stsTotal.Name = "stsTotal";
            stsTotal.Size = new Size(472, 30);
            stsTotal.TabIndex = 5;
            stsTotal.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Font = new Font("Candara", 12F);
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(177, 24);
            toolStripStatusLabel1.Text = "Total de Asistencias:";
            // 
            // sstTotal
            // 
            sstTotal.Font = new Font("Candara", 12F);
            sstTotal.Name = "sstTotal";
            sstTotal.Size = new Size(21, 24);
            sstTotal.Text = "0";
            // 
            // btnRegresar
            // 
            btnRegresar.BackColor = Color.FromArgb(156, 39, 176);
            btnRegresar.Font = new Font("Cascadia Code", 12F);
            btnRegresar.ForeColor = SystemColors.ButtonHighlight;
            btnRegresar.Location = new Point(314, 10);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(146, 43);
            btnRegresar.TabIndex = 4;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = false;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Font = new Font("Cascadia Code", 12F);
            lblMatricula.Location = new Point(150, 18);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(0, 27);
            lblMatricula.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cascadia Code", 12F);
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(132, 27);
            label1.TabIndex = 2;
            label1.Text = "Matricula:";
            // 
            // dgvHistorial
            // 
            dgvHistorial.BackgroundColor = Color.White;
            dgvHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorial.Dock = DockStyle.Fill;
            dgvHistorial.GridColor = Color.FromArgb(249, 249, 249);
            dgvHistorial.Location = new Point(0, 0);
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.RowHeadersWidth = 51;
            dgvHistorial.Size = new Size(472, 410);
            dgvHistorial.TabIndex = 0;
            // 
            // frmHistorial
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 229, 245);
            ClientSize = new Size(472, 517);
            Controls.Add(splitContainer1);
            Name = "frmHistorial";
            Text = "Historial";
            Load += frmHistorial_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            stsTotal.ResumeLayout(false);
            stsTotal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Button btnRegresar;
        private Label lblMatricula;
        private Label label1;
        private DataGridView dgvHistorial;
        private StatusStrip stsTotal;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel sstTotal;
    }
}