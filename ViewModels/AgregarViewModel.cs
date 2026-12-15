using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;
using System.Windows.Input;
using TBD_RegistroBibliotecasConectado.Data;
using TBD_RegistroBibliotecasConectado.Models;

namespace TBD_RegistroBibliotecasConectado.ViewModels
{
    public class AgregarViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public event Action? Terminado;
        public ICommand GuardarCommand { get; set; }
        public ICommand CancelarCommand { get; set; }

        private string error = "";
        private string anio = "";
        private Libro libro = new();

        public string Error
        {
            get { return error; }
            set { error = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Error))); }
        }

        public string Anio
        {
            get { return anio; }
            set { anio = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Anio))); }
        }

        public Libro Libro
        {
            get { return libro; }
            set { libro = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Libro))); }
        }

        LibroService context = new();

        public AgregarViewModel()
        {
            GuardarCommand = new RelayCommand(Guardar);
            CancelarCommand = new RelayCommand(() => Terminado?.Invoke());
        }

        public void Limpiar()
        {
            Libro = new Libro();
            Anio = string.Empty;
            Error = string.Empty;
        }

        public void Guardar()
        {
            if (string.IsNullOrWhiteSpace(Libro.Titulo))
            {
                Error = "El título no puede estar vacío";
                return;
            }
            if (string.IsNullOrWhiteSpace(Libro.Autor))
            {
                Error = "Escriba el autor del libro";
                return;
            }

            Libro.AnioPublicacion = null;

            if (!string.IsNullOrWhiteSpace(Anio))
            {
                if (!short.TryParse(Anio, out short valor) || valor <= 0)
                {
                    Error = "Escribe un año válido";
                    return;
                }

                Libro.AnioPublicacion = valor;
            }

            try
            {
                context.AgregarDato(Libro);
                Terminado?.Invoke();
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
        }
    }
}