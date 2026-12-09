using System;
using System.Collections.Generic;
using System.Text;

namespace TBD_RegistroBibliotecasConectado.Models
{
    public class Libro
    {
        public int IdLibro { get; set; }
        public string? Titulo { get; set; }
        public string? Autor { get; set; }
        public string? Editorial { get; set; }
        public int? AnioPublicacion { get; set; }
        public string? Categoria { get; set; }
        public string? ISBN { get; set; }
    }
}
