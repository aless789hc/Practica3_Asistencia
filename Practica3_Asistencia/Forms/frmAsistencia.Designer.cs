namespace Practica3_Asistencia.Forms
{
    partial class frmAsistencia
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
            ckbTodos = new CheckBox();
            label1 = new Label();
            txtBuscar = new TextBox();
            dtpFecha = new DateTimePicker();
            dgvAsistencia = new DataGridView();
            stsPre = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            stsContAsis = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAsistencia).BeginInit();
            stsPre.SuspendLayout();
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
            splitContainer1.Panel1.Controls.Add(stsPre);
            splitContainer1.Panel1.Controls.Add(ckbTodos);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(txtBuscar);
            splitContainer1.Panel1.Controls.Add(dtpFecha);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvAsistencia);
            splitContainer1.Size = new Size(862, 579);
            splitContainer1.SplitterDistance = 130;
            splitContainer1.TabIndex = 0;
            // 
            // ckbTodos
            // 
            ckbTodos.AutoSize = true;
            ckbTodos.Location = new Point(670, 82);
            ckbTodos.Name = "ckbTodos";
            ckbTodos.Size = new Size(71, 24);
            ckbTodos.TabIndex = 1;
            ckbTodos.Text = "Todos";
            ckbTodos.UseVisualStyleBackColor = true;
            ckbTodos.CheckedChanged += ckbTodos_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 40);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 4;
            label1.Text = "Buscar";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(34, 63);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(366, 27);
            txtBuscar.TabIndex = 3;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(468, 12);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(345, 27);
            dtpFecha.TabIndex = 0;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // dgvAsistencia
            // 
            dgvAsistencia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsistencia.Dock = DockStyle.Fill;
            dgvAsistencia.Location = new Point(0, 0);
            dgvAsistencia.Name = "dgvAsistencia";
            dgvAsistencia.RowHeadersWidth = 51;
            dgvAsistencia.Size = new Size(862, 445);
            dgvAsistencia.TabIndex = 0;
            dgvAsistencia.CellContentDoubleClick += dgvAsistencia_CellContentDoubleClick;
            dgvAsistencia.CellDoubleClick += dgvAsistencia_CellDoubleClick;
            // 
            // stsPre
            // 
            stsPre.ImageScalingSize = new Size(20, 20);
            stsPre.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, stsContAsis });
            stsPre.Location = new Point(0, 104);
            stsPre.Name = "stsPre";
            stsPre.Size = new Size(862, 26);
            stsPre.TabIndex = 5;
            stsPre.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(165, 20);
            toolStripStatusLabel1.Text = "Contador de Asistencia:";
            // 
            // stsContAsis
            // 
            stsContAsis.Name = "stsContAsis";
            stsContAsis.Size = new Size(17, 20);
            stsContAsis.Text = "0";
            // 
            // frmAsistencia
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(862, 579);
            Controls.Add(splitContainer1);
            Name = "frmAsistencia";
            Text = "frmAsistencia";
            Load += frmAsistencia_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAsistencia).EndInit();
            stsPre.ResumeLayout(false);
            stsPre.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private DateTimePicker dtpFecha;
        private DataGridView dgvAsistencia;
        private CheckBox ckbTodos;
        private Label label1;
        private TextBox txtBuscar;
        private StatusStrip stsPre;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel stsContAsis;
    }
}