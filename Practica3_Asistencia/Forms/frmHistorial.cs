using Practica3_Asistencia.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Practica3_Asistencia.Forms
{
    public partial class frmHistorial : Form
    {
        int id;
        string matriculaA;
        public frmHistorial()
        {
            InitializeComponent();
            

        }
        public frmHistorial(int idAlumno, string matricula)
        {
            InitializeComponent();
            id = idAlumno;
            matriculaA = matricula;
            historial();
            
        }
        private void historial()
        {
            Datos datos = new Datos();
            DataSet ds = datos.ejecutar($"SELECT fecha as Fecha,estado as Estado FROM Asistencia WHERE idAlumno={id}");
            lblMatricula.Text = matriculaA;
            if (ds != null)
            {
                dgvHistorial.DataSource = ds.Tables[0];

            }
            
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void colorear()
        {
            for (int i = 0; i < dgvHistorial.RowCount; i++)
            {
                string estado = dgvHistorial.Rows[i].Cells["estado"].Value?.ToString();
                if (estado == "Presente")
                {
                    dgvHistorial.Rows[i].Cells["estado"].Style.BackColor = Color.FromArgb(189, 236, 182);
                }
                else
                {
                    dgvHistorial.Rows[i].Cells["estado"].Style.BackColor = Color.FromArgb(255, 153, 135);
                }
            }

        }

        private void frmHistorial_Load(object sender, EventArgs e)
        {
            colorear();
            contador();
        }
        private void contador()
        {
            int asistencia = 0;

            for (int i = 0; i < dgvHistorial.RowCount; i++)
            {
                string estado = dgvHistorial.Rows[i].Cells["estado"].Value?.ToString();
                //El operador `?.` se llama **null condicional**. Significa:
                //"Si Value es null, no hagas nada y devuelve null"
                //"Si Value NO es null, continúa con lo que sigue"
                //Sin el ? si Value fuera null, .ToString() lanzaría una excepción y tronaría el programa.
                if (estado == "Presente")
                {
                    asistencia++;
                }

            }

            sstTotal.Text = asistencia.ToString() + "/" + dgvHistorial.RowCount;
        }
    }
}
