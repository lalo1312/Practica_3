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
        bool actualizar = false;
        public frmReporte()
        {
            InitializeComponent();
        }

        private void frmReporte_Activated(object sender, EventArgs e)
        {
            try
            {
                if (actualizar == false)
                {

                    ds = dato.consulta($"SELECT*FROM Registro");
                    dgvAlumnos.DataSource = ds.Tables[0];
                    actualizar = true;
                }
            }
            catch (Exception ex) { }
        }

        private void cboxGrupo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try 
            {
                if (actualizar == true) 
                {
                    string grupo= cboxGrupo.Text;
                    string fecha = dtpFecha.Value.ToString("yyyy-MM-dd"); 

                    ds = dato.consulta($"SELECT a.* FROM Alumnos a JOIN Registro r ON a.idControl = r.idControlFK WHERE a.grupo = '{grupo}' AND r.fecha = '{fecha}';");
                    dgvAlumnos.DataSource = ds.Tables[0];
                }
            }
            catch (Exception ex) { }
        }
    }
}
