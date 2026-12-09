
using CommunityToolkit.Mvvm.Input;
using TBD_RegistroBibliotecasConectado.Models;
using TBD_RegistroBibliotecasConectado.Data;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows;

namespace TBD_RegistroBibliotecasConectado.ViewModels
{
    public class LibroViewModel : INotifyPropertyChanged
    {
        Libro? libro;
        string titulo = "";
        string autor = "";
        string editorial = "";
        string anioTexto = "";
        string categoria = "";
        string isbn = "";

        LibroService context = new LibroService();

        public ObservableCollection<Libro> ListaLibro { get; set; }

        public string Titulo
        {
            get { return titulo; }
            set
            {
                titulo = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Titulo)));
            }
        }

        public string Autor
        {
            get { return autor; }
            set
            {
                autor = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Autor)));
            }
        }

        public string Editorial
        {
            get { return editorial; }
            set
            {
                editorial = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Editorial)));
            }
        }

        public string AnioTexto
        {
            get { return anioTexto; }
            set
            {
                anioTexto = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AnioTexto)));
            }
        }

        public string Categoria
        {
            get { return categoria; }
            set
            {
                categoria = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Categoria)));
            }
        }

        public string ISBN
        {
            get { return isbn; }
            set
            {
                isbn = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ISBN)));
            }
        }

        public Libro? LibroSeleccionado
        {
            get { return libro; }
            set
            {
                libro = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LibroSeleccionado)));
            }
        }

        public ICommand AgregarCommand { get; set; }
        public ICommand EliminarCommand { get; set; }

        public LibroViewModel()
        {
            ListaLibro = new ObservableCollection<Libro>(context.ObtenerDatos());

            AgregarCommand = new RelayCommand(Agregar);
            EliminarCommand = new RelayCommand(Eliminar);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void Agregar()
        {
            if (string.IsNullOrWhiteSpace(Titulo) ||
                string.IsNullOrWhiteSpace(Autor) ||
                string.IsNullOrWhiteSpace(ISBN))
            {
                MessageBox.Show("Complete los campos obligatorios.");
                return;
            }

            int? anio = null;

            if (!string.IsNullOrWhiteSpace(AnioTexto))
            {
                if (!int.TryParse(AnioTexto, out int resultado))
                {
                    MessageBox.Show("Ingrese un año válido.");
                    return;
                }

                anio = resultado;
            }

            try
            {
                Libro nuevoLibro = new Libro()
                {
                    Titulo = Titulo,
                    Autor = Autor,
                    Editorial = Editorial,
                    AnioPublicacion = anio,
                    Categoria = Categoria,
                    ISBN = ISBN
                };

                context.AgregarDato(nuevoLibro);
                ListaLibro.Add(nuevoLibro);

                Titulo = "";
                Autor = "";
                Editorial = "";
                AnioTexto = "";
                Categoria = "";
                ISBN = "";

                MessageBox.Show("Libro agregado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message);
            }
        }

        public void Eliminar()
        {
            if (LibroSeleccionado == null)
            {
                MessageBox.Show("Seleccione un libro.");
                return;
            }
              
            try
            {
                if (MessageBox.Show("¿Desea eliminar este libro?",
                    "Confirmar", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    context.EliminarDato(LibroSeleccionado.IdLibro);

                    ListaLibro.Remove(LibroSeleccionado);
                    LibroSeleccionado = null;

                    MessageBox.Show("Libro eliminado correctamente.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }
    }
}
