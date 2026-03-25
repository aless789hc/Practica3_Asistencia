using Practica3_Asistencia.Forms;

namespace Practica3_Asistencia
{
    public partial class frmAlumnos : Form
    {
        public frmAlumnos()
        {
            InitializeComponent();
        }

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            frmRegistro registro = new frmRegistro();
            registro.ShowDialog();
        }

        private void btnBusqueda_Click(object sender, EventArgs e)
        {

            frmBuscar buscar = new frmBuscar();
            buscar.ShowDialog();

        }

        private void btnAsistencia_Click(object sender, EventArgs e)
        {
            frmAsistencia asistencia = new frmAsistencia();
            asistencia.ShowDialog();
        }
    }
}
