using Practica3_Asistencia.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Practica3_Asistencia.Forms
{
    public partial class frmRegistro : Form
    {
        Datos datos = new Datos();
        int id = 0;
        bool updating = false;
        Datos dt = new Datos();
        public frmRegistro()
        {
            InitializeComponent();

        }
        public frmRegistro(int id, int matricula, string nombre, string apePat,string apeMat, string correo,decimal promedio)
        {
            InitializeComponent();
            this.id = id;

            txtMatricula.Text = matricula.ToString();
            txtNombre.Text = nombre;
            txtApePat.Text = apePat;
            txtApeMat.Text = apeMat;
            txtCorreo.Text = correo;
            nmuPromedio.Value = promedio;
            updating = true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (updating == false)
            {
                bool resultado = dt.ejecutarComando(
                    $"Insert into Alumno (alum_Matricula,alum_Nombre,alum_Apellido_Pat,alum_Apellido_Mat,alum_Correo,alum_Promedio) " +
                    $"values ('{Convert.ToInt32(txtMatricula.Text)}','{txtNombre.Text}','{txtApePat.Text}','{txtApeMat.Text}','{txtCorreo.Text}','{Convert.ToDecimal(nmuPromedio.Value)}')"
                    );
                if (resultado)
                {
                    MessageBox.Show("Alumno agregado correctamente");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al agregar al Alumno");
                }
            }
            else
            {
                bool resultado = dt.ejecutarComando(
                $"Update Alumno set alum_Matricula='{Convert.ToInt32(txtMatricula.Text)}', alum_Nombre='{txtNombre.Text}', alum_Apellido_Pat='{txtApePat.Text}', alum_Apellido_Mat='{txtApeMat.Text}', alum_Correo='{txtCorreo.Text}', alum_Promedio='{Convert.ToDecimal(nmuPromedio.Value)}' " +
                $"where idAlumno={id}");

                if (resultado)
                {
                    MessageBox.Show("Alumno Actualizado correctamente");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al actualizar al Alumno");
                }
            }
        }
    }
}
