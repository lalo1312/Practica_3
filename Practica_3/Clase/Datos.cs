using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;
using System.Data;
using System.Security.Cryptography.X509Certificates;
namespace Practica_3.Clase
{
    internal class Datos
    {
        string cadConexion = "server = localhost; user=lalo;pwd=lalo1312;Database=Asistencia";
        MySqlConnection conexion;
        DataSet dt;
        public void conectar() 
        {
            try
            {
                conexion = new MySqlConnection(cadConexion);
                conexion.Open();
               
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Error de Conexion");
            }

           
        }

        public void desconectar() 
        {
            try
            {
                if (conexion != null)
                {
                    conexion.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo desconectar");
            }
        }

        public DataSet consulta(string consulta)
        {
            try
            {
                conectar();
                dt = new DataSet();
                MySqlDataAdapter dataA = new MySqlDataAdapter(consulta, conexion);
                dataA.Fill(dt);
                return dt;
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Error en la consulta");
                return null;
            }
        }

        public bool comando(string comando) 
        {
            try
            {
                conectar();
                MySqlCommand cmd= new MySqlCommand(comando,conexion);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { return false; } 
        }
    }
}
