using System.Data;
using System.Data.SqlClient;

namespace ONPE_tarea.Models
{
    public class VotosDAO
    {

        ConexionDB conexionDB = new ConexionDB();
        SqlCommand cmd = new SqlCommand();

        public List<Votos> ObtenerVotosExtranjero()
        {
            List<Votos> lista = new List<Votos>();

            cmd.Connection = conexionDB.AbrirConexion();
            cmd.CommandText = "usp_getVotosExtranjero";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Clear();
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Votos voto = new Votos
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Detalle = reader["DPD"].ToString(),
                        TotalVotos = Convert.ToInt32(reader["TV"]),
                        PTotalVotos = reader["PTV"].ToString(),
                        TotalAusentes = Convert.ToInt32(reader["TA"]),
                        PTotalAusentes = reader["PTA"].ToString(),
                        ElectoresHabiles = Convert.ToInt32(reader["EH"])
                    };

                    lista.Add(voto);
                }
            }
            cmd.Dispose();
            conexionDB.CerrarConexion();

            return lista;
        }

        public List<Votos> ObtenerVotosPeru()
        {
            List<Votos> lista = new List<Votos>();

            cmd.Connection = conexionDB.AbrirConexion();
            cmd.CommandText = "usp_getVotosPeru";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Clear();
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Votos voto = new Votos
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Detalle = reader["DPD"].ToString(),
                        TotalVotos = Convert.ToInt32(reader["TV"]),
                        PTotalVotos = reader["PTV"].ToString(),
                        TotalAusentes = Convert.ToInt32(reader["TA"]),
                        PTotalAusentes = reader["PTA"].ToString(),
                        ElectoresHabiles = Convert.ToInt32(reader["EH"])
                    };

                    lista.Add(voto);
                }
            }
            cmd.Dispose();
            conexionDB.CerrarConexion();

            return lista;
        }



        public List<Votos> ObtenerVotosDepartamento(String Departamento)
        {
            List<Votos> lista = new List<Votos>();

            cmd.Connection = conexionDB.AbrirConexion();
            cmd.CommandText = "usp_getVotosDepartamento";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Clear();

            cmd.Parameters.AddWithValue("@Departamento", Departamento);

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Votos voto = new Votos
                    {
                        Detalle = reader["DPD"].ToString(),
                        TotalVotos = Convert.ToInt32(reader["TV"]),
                        PTotalVotos = reader["PTV"].ToString(),
                        TotalAusentes = Convert.ToInt32(reader["TA"]),
                        PTotalAusentes = reader["PTA"].ToString(),
                        ElectoresHabiles = Convert.ToInt32(reader["EH"])
                    };

                    lista.Add(voto);
                }
            }
            cmd.Dispose();
            conexionDB.CerrarConexion();

            return lista;
        }

        public List<Votos> ObtenerVotosProvincia(String Provincia)
        {
            List<Votos> lista = new List<Votos>();

            cmd.Connection = conexionDB.AbrirConexion();
            cmd.CommandText = "usp_getVotosProvincia";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Clear();

            cmd.Parameters.AddWithValue("@Provincia", Provincia);

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Votos voto = new Votos
                    {
                        Detalle = reader["DPD"].ToString(),
                        TotalVotos = Convert.ToInt32(reader["TV"]),
                        PTotalVotos = reader["PTV"].ToString(),
                        TotalAusentes = Convert.ToInt32(reader["TA"]),
                        PTotalAusentes = reader["PTA"].ToString(),
                        ElectoresHabiles = Convert.ToInt32(reader["EH"])
                    };

                    lista.Add(voto);
                }
            }
            cmd.Dispose();
            conexionDB.CerrarConexion();

            return lista;
        }

        public List<Votos> ObtenerVotos(int inicio = 1, int fin = 30)
        {
            List<Votos> lista = new List<Votos>();

            cmd.Connection = conexionDB.AbrirConexion();

            cmd.CommandText = @"SELECT 
                SUM(TV) AS TV,
                CONCAT(CAST((SUM(TV) * 100.0) / (SUM(TV) + SUM(TA)) AS DECIMAL(10,3)), '%') AS PTV,
                SUM(TA) AS TA,
                CONCAT(CAST((SUM(TA) * 100.0) / (SUM(TV) + SUM(TA)) AS DECIMAL(10,3)), '%') AS PTA,
                SUM(EH) AS EH
                FROM vListaVotantes
                WHERE idDepartamento BETWEEN @inicio AND @fin";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@inicio", inicio);
            cmd.Parameters.AddWithValue("@fin", fin);

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    Votos voto = new Votos
                    {
                        TotalVotos = Convert.ToInt32(reader["TV"]),
                        PTotalVotos = reader["PTV"].ToString(),
                        TotalAusentes = Convert.ToInt32(reader["TA"]),
                        PTotalAusentes = reader["PTA"].ToString(),
                        ElectoresHabiles = Convert.ToInt32(reader["EH"])
                    };

                    lista.Add(voto);
                }
            }

            return lista;
        }

    }
}
