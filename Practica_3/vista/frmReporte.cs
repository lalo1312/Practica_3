using Practica_3.Clase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Practica_3.vista
{
    public partial class frmReporte : Form
    {
        Datos dato = new Datos();
        DataSet ds;

        public frmReporte()
        {
            InitializeComponent();
        }

        private void frmReporte_Activated(object sender, EventArgs e)
        {
            Actualizar();
        }

        private void cboxGrupo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                string grupo = cboxGrupo.Text;
                string fecha = dtpFecha.Value.ToString("yyyy-MM-dd");

                ds = dato.consulta($"SELECT a.* FROM Alumnos a JOIN Registro r ON a.idControl = r.idControlFK WHERE a.grupo = '{grupo}' AND r.fecha = '{fecha}';");
                dgvAlumnos.DataSource = ds.Tables[0];

            }
            catch (Exception ex) { }
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                string fecha = dtpFecha.Value.ToString("yyyy-MM-dd");
                ds = dato.consulta($"SELECT*FROM Registro WHERE Fecha='{fecha}' ");
                dgvAlumnos.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {

            }
        }

        private void btnTodas_Click(object sender, EventArgs e)
        {
            Actualizar();
        }

        public void Actualizar()
        {
            try
            {
                ds = dato.consulta($"SELECT*FROM Registro");
                dgvAlumnos.DataSource = ds.Tables[0];
            }
            catch (Exception ex) { }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNumControl.Text != "")
                {
                    int num = Convert.ToInt32(txtNumControl.Text);
                    ds = dato.consulta($"SELECT*FROM Registro WHERE idControlFK='{num}'");
                    dgvAlumnos.DataSource=ds.Tables[0];
                }
            }
            catch (Exception ex) 
            { 
                MessageBox.Show("Numero Invalido");
            }
        }

        private void txtNumControl_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
