using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace ONPE_tarea.Models
{
    public class FiltroDAO
    {
        ConexionDB conexionDB = new ConexionDB();
        SqlCommand cmd = new SqlCommand();

        public List<Filtro> ObtenerFiltros(string obtener, int id = 0)
        {
            List<Filtro> filtros = new List<Filtro>();

            string procedimiento = string.Empty;
            string query = string.Empty;
            string typeParameter = string.Empty;

            string idReturn = "";
            string nameReturn = "Detalle";

            switch (obtener)
            {
                case "Departamento":

                    if (id == 0)
                        query = "select * from vDepartamentos where idDepartamento Between 1 and 25";
                    else
                        query = "select * from vDepartamentos where idDepartamento Between 26 and 30";

                    idReturn = "idDepartamento";

                    break;

                case "Provincias":

                    procedimiento = "usp_getProvincias";
                    typeParameter = "@idDepartamento";
                    idReturn = "idProvincia";

                    break;

                case "Distritos":

                    procedimiento = "usp_getDistritos";
                    typeParameter = "@idProvincia";
                    idReturn = "idDistrito";

                    break;

                case "Locales":

                    procedimiento = "usp_getLocalesVotacion";
                    typeParameter = "@idDistrito";
                    idReturn = "idLocalVotacion";
                    nameReturn = "RazonSocial";

                    break;

                case "Mesas":

                    procedimiento = "usp_getGruposVotacion";
                    typeParameter = "@idLocalVotacion";
                    idReturn = "idGrupoVotacion";

                    break;
            }

            cmd.Connection = conexionDB.AbrirConexion();
            cmd.Parameters.Clear();

            if (procedimiento != string.Empty)
            {
                cmd.CommandText = procedimiento;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue(typeParameter, id);
            }
            else
            {
                cmd.CommandText = query;
                cmd.CommandType = CommandType.Text;
            }

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Filtro filtro = new Filtro
                    {
                        Id = Convert.ToInt32(reader[idReturn]),
                        Detalle = reader[nameReturn].ToString()
                    };

                    filtros.Add(filtro);
                }
            }

            cmd.Dispose();
            conexionDB.CerrarConexion();

            return filtros;
        }

    }
}
