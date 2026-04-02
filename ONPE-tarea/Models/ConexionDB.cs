using System.Data;
using System.Data.SqlClient;

namespace ONPE_tarea.Models
{
    public class ConexionDB
    {
        SqlConnection conexion = new SqlConnection("Data Source=sql8006.site4now.net;Persist Security Info=True; Initial Catalog=db_ac6841_onpe; User ID=db_ac6841_onpe_admin;Password=Senati2026@;Pooling=False;MultipleActiveResultSets=False;Encrypt=False;TrustServerCertificate=False;");

        public SqlConnection AbrirConexion()
        {
            try
            {
                if (conexion.State == ConnectionState.Closed)
                    conexion.Open();

                Console.WriteLine("Conexion establecida correctamente");
                return conexion;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error de conexion: " + ex.Message);
                throw;
            }
        }

        public SqlConnection CerrarConexion()
        {
            if (conexion.State == ConnectionState.Open)
                conexion.Close();
            return conexion;
        }

        public void probarSQL()
        {
            using (SqlConnection conn = AbrirConexion())
            {
                string query = "SELECT Detalle FROM Departamento";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Console.WriteLine("Consulta ejecutada correctamente");
                }
            }
        }

    }
}
