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
    public partial class frmRegistroAlumno : Form
    {
        int NumControl;
        string nombre;
        string pApellido;
        string sApellido;
        string Grupo;

        Datos datos= new Datos();
        public frmRegistroAlumno()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            

            try 
            {
                if (txtNombre.Text != "" && txtNumControl.Text != "" && txtpApellido.Text != ""&& txtsApellido.Text!=""&& cboxGrupo.Text!="")
                {
                    NumControl = Convert.ToInt32(txtNumControl.Text);
                    nombre = txtNombre.Text;
                    pApellido = txtpApellido.Text;
                    sApellido = txtsApellido.Text;
                    Grupo = cboxGrupo.Text;


                    if (Registrar(NumControl, nombre, pApellido, sApellido,Grupo)) 
                    {
                        MessageBox.Show("Alumno Registrado");
                        this.Close();
                    } 

                }
                else 
                {
                    MessageBox.Show("Llene todos los campos");
                }
            }
            catch(Exception ex) 
            {
                MessageBox.Show("Num control invalido"); 
            }
        }

        public bool Registrar(int num, string nom, string pApellido, string sApellido, string Grupo)
        {
            

            bool si = datos.comando("INSERT INTO Alumnos(idControl,Nombre,pApellido,sApellido,Grupo)" +
                               $"VALUES ({num},'{nom}','{pApellido}','{sApellido}','{Grupo}')");

            return si;
        }
    }
}
