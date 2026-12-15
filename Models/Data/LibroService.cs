using MySqlConnector;
using TBD_RegistroBibliotecasConectado.Models;

namespace TBD_RegistroBibliotecasConectado.Data
{
    public class LibroService
    {
        string cadenaConexion = "Server=localhost;User=root;Password=root;Database=BibliotecaConec;Port=3306";

        public List<Libro> ObtenerDatos()
        {
            List<Libro> lista = new();

            using (var conexion = new MySqlConnection(cadenaConexion))
            using (var comando = new MySqlCommand("SELECT * FROM Libros", conexion))
            {
                conexion.Open();

                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Libro l = new Libro();
                        l.IdLibro = lector.GetInt32("IdLibro");
                        l.Titulo = lector.GetString("Titulo");
                        l.Autor = lector.GetString("Autor");
                        l.Editorial = lector["Editorial"] as string;
                        l.AnioPublicacion = lector["AnioPublicacion"] as short?;
                        l.Categoria = lector["Categoria"] as string;
                        l.ISBN = lector["ISBN"] as string;
                        lista.Add(l);
                    }
                }
            }

            return lista;
        }

        public void AgregarDato(Libro l)
        {
            using (var conexion = new MySqlConnection(cadenaConexion))
            using (var comando = new MySqlCommand("INSERT INTO Libros (Titulo, Autor, Editorial, AnioPublicacion, Categoria, ISBN) VALUES (@titulo, @autor, @editorial, @anio, @categoria, @isbn)", conexion))
            {
                comando.Parameters.AddWithValue("@titulo", l.Titulo);
                comando.Parameters.AddWithValue("@autor", l.Autor);
                comando.Parameters.AddWithValue("@editorial", l.Editorial);
                comando.Parameters.AddWithValue("@anio", l.AnioPublicacion);
                comando.Parameters.AddWithValue("@categoria", l.Categoria);
                comando.Parameters.AddWithValue("@isbn", string.IsNullOrWhiteSpace(l.ISBN) ? null : l.ISBN);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void EliminarDato(int id)
        {
            using (var conexion = new MySqlConnection(cadenaConexion))
            using (var comando = new MySqlCommand("DELETE FROM Libros WHERE IdLibro = @id", conexion))
            {
                comando.Parameters.AddWithValue("@id", id);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
    }
}