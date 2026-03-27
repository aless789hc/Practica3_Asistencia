using Practica3_Asistencia.Clases;
using System.Data;

namespace Practica3_Asistencia.Forms
{
    public partial class frmAsistencia : Form
    {
        Datos datos = new Datos();
        DataSet ds;
        int id = 0;
        bool ok = true;
        string fecha = "";
        int cont;
        public frmAsistencia()
        {
            InitializeComponent();
        }




        private void frmAsistencia_Load(object sender, EventArgs e)
        {

            //select A.idAlumno AS idAlumno, A.alum_Matricula,CONCAT(A.alum_Nombre, ' ', A.alum_Apellido_Pat, ' ', alum_Apellido_Mat), asi.estado,asi.fecha
            // from Asistencia asi join Alumno A ON A.idAlumno = asi.idAlumno;
            DataSet ds = datos.ejecutar("Select A.idAlumno AS idAlumno,A.alum_Matricula as Matricula,CONCAT(A.alum_Nombre,' ',A.alum_Apellido_Pat,' ',A.alum_Apellido_Mat) As Nombre_Completo,asi.estado as Estado From Asistencia asi join Alumno A ON A.idAlumno=asi.idAlumno");

            DataSet date = datos.ejecutar("Select fecha from Asistencia");
            
            if (ds != null)
            {
                dgvAsistencia.DataSource = ds.Tables[0];
                dgvAsistencia.Columns["idAlumno"].Visible = false;
                dtpFecha.ValueChanged -= dtpFecha_ValueChanged; // Evitar doble disparo
                dtpFecha.Value = DateTime.Today;
                dtpFecha.ValueChanged += dtpFecha_ValueChanged;
               
                cargarFecha();
                colorear();
                


            }
            

        }

        private void dgvAsistencia_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvAsistencia_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    // cuando de doble click se cambia ya sea a presente o a falta
                    fecha = dtpFecha.Value.ToString("yyyy-MM-dd");
                    id = Convert.ToInt32(dgvAsistencia.Rows[e.RowIndex].Cells["idAlumno"].Value);
                    var estado = dgvAsistencia.Rows[e.RowIndex].Cells[3].Value.ToString();
                    if (estado == "Falta")
                    {
                        estado = "Presente";
                        dgvAsistencia.Rows[e.RowIndex].Cells[3].Value = "Presente";

                    }
                    else
                    {
                        estado = "Falta";
                        dgvAsistencia.Rows[e.RowIndex].Cells[3].Value = "Falta";
                    }
                    colorear();
                    bool resultado = datos.ejecutarComando($"UPDATE Asistencia SET estado='{estado}' WHERE idAlumno={id} AND fecha='{fecha}'");
                    ok = resultado;
                    if (ok)
                    {
                        MessageBox.Show("Asistencia guardada correctamente.");

                    }
                    else
                    {
                        MessageBox.Show("Error al actualizar la asistencia.");
                    }
                    contador();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}\n\nDetalle: {ex.InnerException?.Message}");
            }
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            // cada vez que se cambie el valor de la fecha ejecute el metodo 
            cargarFecha();
            ckbTodos.Checked = false;
            contador();
            colorear();

        }
        private void cargarFecha()
        {
            try
            {
                
                string fecha = dtpFecha.Value.ToString("yyyy-MM-dd");// concierte la fecha al formato de MYSQL
                DateTime fechaSeleccionada = dtpFecha.Value.Date; // fecha de tipo de dato DataTime

                if (fechaSeleccionada <= DateTime.Today) // si la fecha seleccionada es la misma fecha o dias anteriores si se puede
                {
                    var checar = datos.ejecutar($"SELECT COUNT(*) AS REN FROM Asistencia WHERE fecha='{fecha}'"); // var en c# es dejarle al programa que adivine el tipo de dato
                    int ren = 0;
                    if (checar != null && checar.Tables.Count > 0 && checar.Tables[0].Rows.Count > 0) // verifico que la tabla no sea nula y que tenga un renglon
                    {
                        ren = Convert.ToInt32(checar.Tables[0].Rows[0]["REN"]); // es 0, porque la base de datos, al hacer el count, lo que devuelve es una tabla con un renglon y una columna,
                                                                                // esa columna se llama REN, y ese renglon tiene el valor del conteo, entonces lo convierto a entero para saber cuantos registros hay en la tabla de asistencia con esa fecha
                    }
                    if (ren == 0)
                    {
                        //si no hay registros en la tabla inserto todos los alumnos
                        bool insertar = datos.ejecutarComando($"Insert into Asistencia (idAlumno,fecha,estado) Select idAlumno,'{fecha}','Falta' from Alumno");
                        if (!insertar)
                        {
                            MessageBox.Show("Error al insertar la fecha");
                            return;
                        }
                    }
                    else
                    {
                        // y si ya hay, solo inserto los registros nuevos que se agregaron despues que no hayan en esa fecha
                        datos.ejecutarComando($"INSERT INTO Asistencia (idAlumno, fecha, estado) Select idAlumno, '{fecha}', 'Falta' From Alumno Where idAlumno NOT IN ( Select idAlumno from Asistencia where fecha='{fecha}')");


                    }
                    // cargo la tabla sin importar si ya habia registros o no, porque si ya habia registros, solo se insertaron los nuevos alumnos, pero los antiguos siguen ahi, entonces cargo la tabla con todos los alumnos y su estado de asistencia
                    DataSet ds = datos.ejecutar("Select A.idAlumno AS idAlumno, A.alum_Matricula as Matricula, CONCAT(A.alum_Nombre,' ',A.alum_Apellido_Pat,' ',A.alum_Apellido_Mat) As Nombre_Completo, asi.estado as Estado From Asistencia asi join Alumno A ON A.idAlumno = asi.idAlumno " +
                        $"Where asi.fecha='{fecha}'");
                    cont = dgvAsistencia.RowCount;
                    if (ds != null)
                    {
                        dgvAsistencia.DataSource = ds.Tables[0];
                        dgvAsistencia.Columns["idAlumno"].Visible = false;
                    }
                    contador();
                    txtBuscar.Clear();

                }
                else
                {
                    MessageBox.Show("No se puede seleccionar una fecha futura.");
                    dtpFecha.Value = DateTime.Today;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message} \n\nDetalle: {ex.InnerException?.Message}");
            }


        }

        private void contador()
        {
            int asistencia = 0;

            for (int i = 0; i < dgvAsistencia.RowCount; i++)
            {
                string estado = dgvAsistencia.Rows[i].Cells["estado"].Value?.ToString();
                //El operador `?.` se llama **null condicional**. Significa:
                //"Si Value es null, no hagas nada y devuelve null"
                //"Si Value NO es null, continúa con lo que sigue"
                //Sin el ? si Value fuera null, .ToString() lanzaría una excepción y tronaría el programa.
                if (estado == "Presente")
                {
                    asistencia++;
                }

            }
            DataSet con = datos.ejecutar("Select count(*) as TOT from Alumno");
            cont = Convert.ToInt32(con.Tables[0].Rows[0]["TOT"]);
            stsContAsis.Text = asistencia.ToString() + "/" + cont;
        }
        private void Buscar()
        {
            fecha = dtpFecha.Value.ToString("yyyy-MM-dd");
            DataSet ds = datos.ejecutar($"Select A.idAlumno, A.alum_Matricula as Matricula,CONCAT(A.alum_Nombre,' ',A.alum_Apellido_Pat,' ',A.alum_Apellido_Mat) As Nombre_Completo, asi.estado as Estado From Asistencia asi join Alumno A ON A.idAlumno = asi.idAlumno Where fecha='{fecha}' And (CONCAT(A.alum_Nombre,' ',A.alum_Apellido_Pat,' ',A.alum_Apellido_Mat) like '%{txtBuscar.Text.Trim()}%' OR A.alum_Matricula like '%{txtBuscar.Text.Trim()}%' OR asi.estado like '%{txtBuscar.Text.Trim()}%')");
            if (ds != null)
            {
                dgvAsistencia.DataSource = ds.Tables[0];
            }
            colorear();
            contador();

        }
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            Buscar();
        }

        private void ckbTodos_CheckedChanged(object sender, EventArgs e)
        {
            var filas = new List<(int idAlumno, string estado)>();
            fecha = dtpFecha.Value.ToString("yyyy-MM-dd");
            if (ckbTodos.Checked)
            {
                for (int i = 0; i < dgvAsistencia.RowCount; i++)
                {
                    dgvAsistencia.Rows[i].Cells[3].Value = "Presente";
                    dgvAsistencia.Rows[i].Cells[3].Style.BackColor = Color.FromArgb(189, 236, 182);
                }
            }
            else
            {
                for (int i = 0; i < dgvAsistencia.RowCount; i++)
                {
                    dgvAsistencia.Rows[i].Cells[3].Value = "Falta";
                    dgvAsistencia.Rows[i].Cells[3].Style.BackColor = Color.FromArgb(255, 153, 135);
                }


            }
            for (int i = 0; i < dgvAsistencia.Rows.Count; i++)
            {
                // Saltar la fila vacía al final del DataGridView
                if (dgvAsistencia.Rows[i].IsNewRow) continue;
                // Saltar si idAlumno es null
                if (dgvAsistencia.Rows[i].Cells["idAlumno"].Value == null) continue;
                int idAlumno = Convert.ToInt32(dgvAsistencia.Rows[i].Cells["idAlumno"].Value);
                string estado = dgvAsistencia.Rows[i].Cells["estado"].Value.ToString();
                filas.Add((idAlumno, estado));
            }
            // hago una cadena de casos, que solo puede ser presente o falta, utilizo el string.Join para unir cada caso con un espacio,
            // y cada caso es un when idAlumno then estado
            // hago una cadena de ids, que es la lista de idAlumno separados por comas, para usar en el where del update|
            string casos = string.Join(" ", filas.Select(f => $"When {f.idAlumno} Then '{f.estado}'"));
            string ids = string.Join(", ", filas.Select(f => f.idAlumno));
            // filas.select es para seleccionar cada fila de la lista de filas, y para cada fila hago un caso, que es un when idAlumno then estado, y luego uno cada caso con un espacio, para formar la cadena de casos
            bool resultado = datos.ejecutarComando(
                    $"UPDATE Asistencia SET estado= CASE idAlumno {casos} END WHERE idAlumno IN ({ids}) AND fecha='{fecha}'");
            // utilizo case porque asi es mas rapido, si lo hago con for se tardaria mas ya que estria actualizando alumn o por alumno y serian muchas consultas
            // el case es como un if/else , pero para sql, entonces le digo que cuando el idAlumno sea igual a cierto valor, entonces el estado es igual a cierto valor
            // y asi para cada alumno, y luego le digo que solo actualice los alumnos que estan en la lista de ids y con la fecha seleccionada
            // como ya uso el CASE no es necesario usar hilos , porque el update se hace en una sola consulta, entonces no se tarda tanto, y no es necesario mostrar un mensaje de carga, ya que el proceso es rapido

            contador();

        }

        private void historialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int idAlumno = Convert.ToInt32(dgvAsistencia.CurrentRow.Cells["idAlumno"].Value);
            string matricula = dgvAsistencia.CurrentRow.Cells["Matricula"].Value.ToString();
            frmHistorial historial = new frmHistorial(idAlumno, matricula);
            historial.ShowDialog();

        }
        private void colorear()
        {
            for (int i = 0; i < dgvAsistencia.RowCount; i++)
            {
                string estado = dgvAsistencia.Rows[i].Cells["estado"].Value?.ToString();
                if (estado == "Presente")
                {
                    dgvAsistencia.Rows[i].Cells[3].Style.BackColor = Color.FromArgb(189, 236, 182);
                }
                else
                {
                    dgvAsistencia.Rows[i].Cells[3].Style.BackColor = Color.FromArgb(255, 153, 135);
                }
            }

        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvAsistencia_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            if (dgvAsistencia.CurrentRow == null) return;
            fecha = dtpFecha.Value.ToString("yyyy-MM-dd");
            id = Convert.ToInt32(dgvAsistencia.CurrentRow.Cells["idAlumno"].Value);
            var estado = dgvAsistencia.CurrentRow.Cells[3].Value.ToString();
            if (estado == "Falta")
            {
                estado = "Presente";
                dgvAsistencia.CurrentRow.Cells[3].Value = "Presente";

            }
            else
            {
                estado = "Falta";
                dgvAsistencia.CurrentRow.Cells[3].Value = "Falta";
            }
            colorear();
            contador();
            bool resultado = datos.ejecutarComando($"UPDATE Asistencia SET estado='{estado}' WHERE idAlumno={id} AND fecha='{fecha}'");
            ok = resultado;
        }

        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            string matricula = txtBuscar.Text.Trim();
            if (e.KeyCode != Keys.Enter) return;
            fecha = dtpFecha.Value.ToString("yyyy-MM-dd");
            for (int i = 0; i < dgvAsistencia.RowCount; i++)
            {
                if (dgvAsistencia.CurrentRow.Cells["Matricula"].Value?.ToString() == matricula)
                {
                    id = Convert.ToInt32(dgvAsistencia.CurrentRow.Cells["idAlumno"].Value);
                    var estado = dgvAsistencia.CurrentRow.Cells[3].Value.ToString();
                    if (estado == "Falta")
                    {
                        estado = "Presente";
                        dgvAsistencia.CurrentRow.Cells[3].Value = "Presente";

                    }
                    else
                    {
                        estado = "Falta";
                        dgvAsistencia.CurrentRow.Cells[3].Value = "Falta";
                    }
                    colorear();
                    contador();
                    bool resultado = datos.ejecutarComando($"UPDATE Asistencia SET estado='{estado}' WHERE idAlumno={id} AND fecha='{fecha}'");
                    break;
                }
                
            }
            txtBuscar.Clear();
        }
    }
}
