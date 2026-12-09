
using TBD_RegistroBibliotecasConectado.Models;
using System.Collections.Generic;
using MySqlConnector;

namespace TBD_RegistroBibliotecasConectado.Data
{
    public class LibroService
    {
        string cadenaConexion = "Server=localhost;User=root;Password=root;Database=BibliotecaConec;Port=3306";

        public List<Libro> ObtenerDatos()
        {
            List<Libro> lista = new();

            using (var conexion = new MySqlConnection(cadenaConexion))
            using (var comando = new MySqlCommand("SELECT * FROM libros", conexion))
            {
                conexion.Open();

                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Libro l = new Libro();

                        l.IdLibro = lector.GetInt32(lector.GetOrdinal("IDLibro"));
                        l.Titulo = lector.GetString(lector.GetOrdinal("Titulo"));
                        l.Autor = lector.GetString(lector.GetOrdinal("Autor"));

                        int colEditorial = lector.GetOrdinal("Editorial");
                        l.Editorial = lector.IsDBNull(colEditorial) ? null : lector.GetString(colEditorial);

                        int colAnio = lector.GetOrdinal("AnioPublicacion");
                        l.AnioPublicacion = lector.IsDBNull(colAnio) ? null : lector.GetInt32(colAnio);

                        int colCat = lector.GetOrdinal("Categoria");
                        l.Categoria = lector.IsDBNull(colCat) ? null : lector.GetString(colCat);

                        int colIsbn = lector.GetOrdinal("ISBN");
                        l.ISBN = lector.IsDBNull(colIsbn) ? null : lector.GetString(colIsbn);

                        lista.Add(l);
                    }
                }
            }

            return lista;
        }

        public void AgregarDato(Libro l)
        {
            using (var conexion = new MySqlConnection(cadenaConexion))
            using (var comando = new MySqlCommand("INSERT INTO libros (Titulo, Autor, Editorial, AnioPublicacion, Categoria, ISBN) VALUES (@titulo, @autor, @editorial, @anio, @categoria, @isbn)", conexion))
            {
                comando.Parameters.AddWithValue("@titulo", l.Titulo);
                comando.Parameters.AddWithValue("@autor", l.Autor);
                comando.Parameters.AddWithValue("@editorial", l.Editorial);
                comando.Parameters.AddWithValue("@anio", l.AnioPublicacion);
                comando.Parameters.AddWithValue("@categoria", l.Categoria);
                comando.Parameters.AddWithValue("@isbn", l.ISBN);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void EliminarDato(int id)
        {
            using (var conexion = new MySqlConnection(cadenaConexion))
            using (var comando = new MySqlCommand("DELETE FROM libros WHERE IDLibro = @id", conexion))
            {
                comando.Parameters.AddWithValue("@id", id);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
    }
}
