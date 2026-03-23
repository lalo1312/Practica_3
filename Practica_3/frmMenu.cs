using Practica_3.Clase;
using Practica_3.vista;
using System.Data;

namespace Practica_3
{
    public partial class FrmMenu : Form
    {
        Datos datos = new Datos();
        DataSet dt;
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegistroA_Click(object sender, EventArgs e)
        {
            frmRegistroAlumno alumno = new frmRegistroAlumno();
            alumno.ShowDialog();
        }

        private void btnRegisAsistencia_Click(object sender, EventArgs e)
        {
            if (txtNumControl.Text != null)
            {
                try
                {
                    string fecha = dtpFecha.Value.ToString("yyyy-MM-dd");
                    int num = Convert.ToInt32(txtNumControl.Text);

                    if (datos.comando("INSERT INTO Registro(idControlFK,Fecha)" +
                                    $"VALUES('{num}','{fecha}')"))

                        MessageBox.Show("Asistencia Registrada");
                    else
                        MessageBox.Show("Numero de control no encontrado");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("NUM INVALIDO");
                }
            }
        }

        private void Asistencias_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmMenu_Activated(object sender, EventArgs e)
        {
            try
            {
                dt = datos.consulta("SELECT*FROM Alumnos");
                if (dt != null)
                {
                    dgvAlumnos.DataSource = dt.Tables[0];
                }
            }
            catch (Exception ex) { }
        }

        private void archivoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReporte asistencia = new frmReporte();
            asistencia.ShowDialog();
        }

        private void cboxGrupo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string opcion = cboxGrupo.Text;

            switch (opcion)
            {
                case "A":
                    try
                    {
                        dt = datos.consulta("SELECT * FROM Alumnos WHERE Grupo = 'A';");
                        if (dt != null)
                        {
                            dgvAlumnos.DataSource = dt.Tables[0];
                        }
                    }
                    catch (Exception ex) { }
                    break;

                case "B":
                    try
                    {
                        dt = datos.consulta("SELECT * FROM Alumnos WHERE Grupo = 'B';");
                        if (dt != null)
                        {
                            dgvAlumnos.DataSource = dt.Tables[0];
                        }
                    }
                    catch (Exception ex) { }
                    break;

                case "C":
                    try
                    {
                        dt = datos.consulta("SELECT * FROM Alumnos WHERE Grupo = 'C';");
                        if (dt != null)
                        {
                            dgvAlumnos.DataSource = dt.Tables[0];
                        }
                    }
                    catch (Exception ex) { }
                    break;


            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNumControl.Text != "")
                {
                    int eliminado = Convert.ToInt32(txtNumControl.Text);
                    datos.comando($"DELETE FROM Registro WHERE idControlFK = '{eliminado}'");
                    datos.comando($"DELETE FROM Alumnos WHERE idControl = '{eliminado}'");

                    MessageBox.Show("Alumno Eliminado");

                    if (dt != null)
                    {
                        dgvAlumnos.DataSource = dt.Tables[0];
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Alumno no Encontrado");
            }
        }
    }
}
