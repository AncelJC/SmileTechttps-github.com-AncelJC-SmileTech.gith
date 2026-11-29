using Microsoft.Data.SqlClient;
using SmileTech.Models;
using System.Data;
using System.Reflection.PortableExecutable;

namespace SmileTech.Repository
{
    public class OdontologoRepository                
    {
        private readonly string _connectionString;

        public OdontologoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }



        public async Task<(List<Odontologo> odontologo, int totalRegistros)>
            ObtenerOdontologoPaginadosSP(int page, int pageSize)
        {
            var lista = new List<Odontologo>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_listarPaginados_odontologos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@page", SqlDbType.Int).Value = page;
                cmd.Parameters.Add("@pageSize", SqlDbType.Int).Value = pageSize;

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new Odontologo
                        {
                            Id = reader.GetInt32(0),
                            Nombres = reader.GetString(1),
                            Apellidos = reader.GetString(2),
                            DocumentoIdentidad = reader.GetString(3),
                            NumeroColegiatura = reader.GetString(4),
                            Telefono = reader.IsDBNull(5) ? null : reader.GetString(5),
                            Email = reader.IsDBNull(6) ? null : reader.GetString(6),
                            EspecialidadId = reader.GetInt32(7),

                            // Posición 8 corresponde a NombreEspecialidad
                            Activo = reader.GetBoolean(9),

                            // Posición 10 corresponde a FechaRegistro
                            FechaRegistro = reader.GetDateTime(10)
                        });
                    }

                    int total = 0;

                    // Segundo conjunto de resultados
                    if (await reader.NextResultAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            total = reader.GetInt32(0);
                        }
                    }

                    return (lista, total);
                }
            }
        }


        public Odontologo ObtenerPorId(int id)
        {
            Odontologo odontologo = null;
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_obtenerPorId_odontologos", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    odontologo = new Odontologo
                    {
                        
                    };
                }
            }
            return odontologo;
        }


    }
}
