using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using TBD_RegistroBibliotecasConectado.Data;
using TBD_RegistroBibliotecasConectado.Models;

namespace TBD_RegistroBibliotecasConectado.ViewModels
{
    public class LibroViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public ICommand EliminarCommand { get; set; }

        private string error = "";
        private Libro? libroSeleccionado;
        private ObservableCollection<Libro> listaLibro = new();

        public string Error
        {
            get { return error; }
            set { error = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Error))); }
        }

        public Libro? LibroSeleccionado
        {
            get { return libroSeleccionado; }
            set { libroSeleccionado = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LibroSeleccionado))); }
        }

        public ObservableCollection<Libro> ListaLibro
        {
            get { return listaLibro; }
            set { listaLibro = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ListaLibro))); }
        }

        LibroService context = new();

        public LibroViewModel()
        {
            EliminarCommand = new RelayCommand(Eliminar);
            Cargar();
        }

        public void Cargar()
        {
            try
            {
                ListaLibro = new ObservableCollection<Libro>(context.ObtenerDatos());
                Error = string.Empty;
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
        }

        public void Eliminar()
        {
            if (LibroSeleccionado == null)
            {
                Error = "Selecciona un libro para eliminar";
                return;
            }

            if (MessageBox.Show("¿Desea eliminar este libro?", "Confirmar", MessageBoxButton.YesNo) == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                context.EliminarDato(LibroSeleccionado.IdLibro);
                Cargar();
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
        }
    }
}