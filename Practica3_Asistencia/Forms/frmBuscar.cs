using OfficeOpenXml;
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
    public partial class frmBuscar : Form
    {
        Datos datos = new Datos();
        DataSet ds;
        public frmBuscar()
        {
            InitializeComponent();
        }

        private void frmBuscar_Load(object sender, EventArgs e)
        {
            //load cuando se ejecuta cuando se abre el form y ya no se vuelve a ejecutar
            DataSet ds = datos.ejecutar("Select idAlumno,alum_Matricula as Matricula,alum_Nombre as Nombre,alum_Apellido_Pat as Apellido_Paterno,alum_Apellido_Mat as Apellido_Materno,alum_Correo as Correo,alum_Promedio as Promedio From Alumno");
            if (ds != null)
            {
                dgvAlumnos.DataSource = ds.Tables[0];
            }

        }

        private void frmBuscar_Activated(object sender, EventArgs e)
        {
            //siempre cuando seleccionas una ventana
            try
            {
                ds = datos.ejecutar("Select * from Alumno");
                if (ds != null)
                {
                    dgvAlumnos.DataSource = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void dgvAlumnos_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            frmRegistro alumno = new frmRegistro(
                Convert.ToInt32(dgvAlumnos.CurrentRow.Cells[0].Value),// idd
                Convert.ToInt32(dgvAlumnos.CurrentRow.Cells[1].Value),// matricula
                dgvAlumnos.CurrentRow.Cells[2].Value.ToString(),// nombre
                dgvAlumnos.CurrentRow.Cells[3].Value.ToString(), // apellido pat
                dgvAlumnos.CurrentRow.Cells[4].Value.ToString(),// apellido mat
                dgvAlumnos.CurrentRow.Cells[5].Value.ToString(),// correo
                Convert.ToDecimal(dgvAlumnos.CurrentRow.Cells[6].Value));// promedio
            alumno.ShowDialog();
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int idAlumno = Convert.ToInt32(dgvAlumnos.CurrentRow.Cells[0].Value);
            if (MessageBox.Show("Desea eliminar al Alumno:" +
                dgvAlumnos.CurrentRow.Cells[1].Value.ToString(), "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bool f = datos.ejecutarComando($"Delete from Alumno where idAlumno=" +
                    $"{idAlumno}");
                if (f)
                {
                    MessageBox.Show("Registro eliminado", "Sistema");

                }
                else
                {
                    MessageBox.Show("Error al eliminar", "Sistema");

                }
            }
        }

        private void registrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRegistro alumno = new frmRegistro();
            alumno.ShowDialog();
        }

        private void importarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String path;
            DialogResult dr = ofdExcel.ShowDialog();
            if (dr == DialogResult.OK)
            {
                path = ofdExcel.FileName;
                ExcelPackage.License.SetNonCommercialPersonal("Alessandra");//libreria no comercial
                using (var package = new ExcelPackage(new FileInfo(path)))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    int columnCount = worksheet.Dimension.Columns;
                    DataTable dt = new DataTable();
                    for (int col = 1; col <= columnCount; col++)
                    {
                        dt.Columns.Add(worksheet.Cells[1, col].Value.ToString());
                    }
                    for (int row = 2; row <= rowCount; row++)
                    {
                        DataRow drNew = dt.NewRow();
                        for (int col = 1; col <= columnCount; col++)
                        {
                            drNew[col - 1] = worksheet.Cells[row, col].Value.ToString();
                        }
                        dt.Rows.Add(drNew);
                        String comando = $"Insert Into Alumno(alum_Matricula,alum_Nombre,alum_Apellido_Pat,alum_Apellido_Mat,alum_Correo,alum_Promedio) VALUES('{drNew.ItemArray[0]}','{drNew.ItemArray[1]}','" +
                            $"{drNew.ItemArray[2]}','{drNew.ItemArray[3]}','{drNew.ItemArray[4]}','{drNew.ItemArray[5]}')";
                        datos.ejecutarComando(comando);
                    }
                }
            }
        }
        private void Busqueda()
        {
            try
            {
                DataSet ds = datos.ejecutar($"Select idAlumno,alum_Matricula as Matricula,alum_Nombre as Nombre,alum_Apellido_Pat as Apellido_Paterno,alum_Apellido_Mat as Apellido_Materno,alum_Correo as Correo,alum_Promedio as Promedio From Alumno Where alum_Nombre like '%{txtBuscar.Text}%' OR alum_Matricula like '%{txtBuscar.Text}%' OR alum_Apellido_Pat like '%{txtBuscar.Text}%' OR alum_Apellido_Mat like '%{txtBuscar.Text}%' OR alum_Correo like '%{txtBuscar.Text}%' OR CAST(idAlumno AS CHAR) like '%{txtBuscar.Text}%' OR CAST(alum_Promedio AS CHAR) like '%{txtBuscar.Text}%'");
                if (ds != null)
                {
                    dgvAlumnos.DataSource = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}\n\nDetalle: {ex.InnerException?.Message}");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Busqueda();
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
