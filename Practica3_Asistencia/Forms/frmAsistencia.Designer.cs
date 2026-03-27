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
            components = new System.ComponentModel.Container();
            splitContainer1 = new SplitContainer();
            stsPre = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            stsContAsis = new ToolStripStatusLabel();
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            menuToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            ckbTodos = new CheckBox();
            label1 = new Label();
            txtBuscar = new TextBox();
            dtpFecha = new DateTimePicker();
            dgvAsistencia = new DataGridView();
            cmsHistorial = new ContextMenuStrip(components);
            historialToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            stsPre.SuspendLayout();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAsistencia).BeginInit();
            cmsHistorial.SuspendLayout();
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
            splitContainer1.Panel1.BackColor = Color.FromArgb(227, 242, 253);
            splitContainer1.Panel1.Controls.Add(stsPre);
            splitContainer1.Panel1.Controls.Add(menuStrip1);
            splitContainer1.Panel1.Controls.Add(ckbTodos);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(txtBuscar);
            splitContainer1.Panel1.Controls.Add(dtpFecha);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvAsistencia);
            splitContainer1.Size = new Size(862, 601);
            splitContainer1.SplitterDistance = 144;
            splitContainer1.TabIndex = 0;
            // 
            // stsPre
            // 
            stsPre.ImageScalingSize = new Size(20, 20);
            stsPre.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, stsContAsis });
            stsPre.Location = new Point(0, 111);
            stsPre.Name = "stsPre";
            stsPre.Size = new Size(862, 33);
            stsPre.TabIndex = 5;
            stsPre.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Font = new Font("Cascadia Code", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(288, 27);
            toolStripStatusLabel1.Text = "Contador de Asistencia:";
            // 
            // stsContAsis
            // 
            stsContAsis.Font = new Font("Cascadia Code", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            stsContAsis.Name = "stsContAsis";
            stsContAsis.Size = new Size(24, 27);
            stsContAsis.Text = "0";
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.FromArgb(49, 197, 253);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(862, 30);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuToolStripMenuItem, salirToolStripMenuItem });
            archivoToolStripMenuItem.Font = new Font("Candara", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(82, 26);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // menuToolStripMenuItem
            // 
            menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            menuToolStripMenuItem.Size = new Size(138, 26);
            menuToolStripMenuItem.Text = "Menu";
            menuToolStripMenuItem.Click += menuToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(138, 26);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // ckbTodos
            // 
            ckbTodos.AutoSize = true;
            ckbTodos.BackColor = Color.FromArgb(33, 150, 243);
            ckbTodos.Font = new Font("Cascadia Code", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ckbTodos.Location = new Point(756, 77);
            ckbTodos.Name = "ckbTodos";
            ckbTodos.Size = new Size(94, 31);
            ckbTodos.TabIndex = 1;
            ckbTodos.Text = "Todos";
            ckbTodos.UseVisualStyleBackColor = false;
            ckbTodos.CheckedChanged += ckbTodos_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cascadia Mono", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 30);
            label1.Name = "label1";
            label1.Size = new Size(91, 30);
            label1.TabIndex = 4;
            label1.Text = "Buscar";
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Cascadia Code", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBuscar.Location = new Point(12, 61);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(407, 31);
            txtBuscar.TabIndex = 3;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            txtBuscar.KeyDown += txtBuscar_KeyDown;
            // 
            // dtpFecha
            // 
            dtpFecha.CalendarFont = new Font("Cascadia Code", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFecha.CalendarMonthBackground = Color.DarkBlue;
            dtpFecha.CalendarTrailingForeColor = Color.SteelBlue;
            dtpFecha.Location = new Point(484, 44);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(345, 27);
            dtpFecha.TabIndex = 0;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // dgvAsistencia
            // 
            dgvAsistencia.AllowUserToAddRows = false;
            dgvAsistencia.BackgroundColor = Color.FromArgb(249, 249, 249);
            dgvAsistencia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsistencia.ContextMenuStrip = cmsHistorial;
            dgvAsistencia.Dock = DockStyle.Fill;
            dgvAsistencia.GridColor = Color.FromArgb(136, 160, 223);
            dgvAsistencia.Location = new Point(0, 0);
            dgvAsistencia.Name = "dgvAsistencia";
            dgvAsistencia.RowHeadersWidth = 51;
            dgvAsistencia.Size = new Size(862, 453);
            dgvAsistencia.TabIndex = 0;
            dgvAsistencia.CellContentDoubleClick += dgvAsistencia_CellContentDoubleClick;
            dgvAsistencia.CellDoubleClick += dgvAsistencia_CellDoubleClick;
            dgvAsistencia.KeyDown += dgvAsistencia_KeyDown;
            // 
            // cmsHistorial
            // 
            cmsHistorial.ImageScalingSize = new Size(20, 20);
            cmsHistorial.Items.AddRange(new ToolStripItem[] { historialToolStripMenuItem });
            cmsHistorial.Name = "cmsHistorial";
            cmsHistorial.Size = new Size(135, 28);
            // 
            // historialToolStripMenuItem
            // 
            historialToolStripMenuItem.Name = "historialToolStripMenuItem";
            historialToolStripMenuItem.Size = new Size(134, 24);
            historialToolStripMenuItem.Text = "Historial";
            historialToolStripMenuItem.Click += historialToolStripMenuItem_Click;
            // 
            // frmAsistencia
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(862, 601);
            Controls.Add(splitContainer1);
            MainMenuStrip = menuStrip1;
            Name = "frmAsistencia";
            Text = "Asistencia";
            Load += frmAsistencia_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            stsPre.ResumeLayout(false);
            stsPre.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAsistencia).EndInit();
            cmsHistorial.ResumeLayout(false);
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
        private ContextMenuStrip cmsHistorial;
        private ToolStripMenuItem historialToolStripMenuItem;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
    }
}