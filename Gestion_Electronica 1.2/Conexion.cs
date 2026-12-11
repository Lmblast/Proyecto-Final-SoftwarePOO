using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Gestion_Electronica_1._1
{
    internal static class ConexionDB
    {
        private static string ObtenerCadenaConexion()
        {
            // Preferimos la cadena del App.config; si no existe, usamos la del settings generado.
            var cs = ConfigurationManager.ConnectionStrings["Gestion_Electronica_1._1.Properties.Settings.ElectronicaConnectionString"];
            if (cs != null && !string.IsNullOrWhiteSpace(cs.ConnectionString))
                return cs.ConnectionString;

            return Properties.Settings.Default.ElectronicaConnectionString;
        }

        public static SqlConnection CrearConexion()
        {
            return new SqlConnection(ObtenerCadenaConexion());
        }

        public static DataTable ConsultaDB(string consulta, params SqlParameter[] parametros)
        {
            DataTable datos = new DataTable();

            try
            {
                using (SqlConnection conexion = CrearConexion())
                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd))
                {
                    cmd.CommandType = CommandType.Text;
                    if (parametros != null && parametros.Length > 0)
                    {
                        cmd.Parameters.AddRange(parametros);
                    }

                    adaptador.Fill(datos);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar la base de datos.\n\n" + ex.Message,
                    "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return datos;
        }

        public static int Ejecutar(string consulta, params SqlParameter[] parametros)
        {
            using (SqlConnection conexion = CrearConexion())
            using (SqlCommand cmd = new SqlCommand(consulta, conexion))
            {
                cmd.CommandType = CommandType.Text;
                if (parametros != null && parametros.Length > 0)
                {
                    cmd.Parameters.AddRange(parametros);
                }

                conexion.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
