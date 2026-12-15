using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;
using System.Windows.Input;

namespace TBD_RegistroBibliotecasConectado.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private object? ventanaActual;

        public object? VentanaActual
        {
            get { return ventanaActual; }
            set { ventanaActual = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VentanaActual))); }
        }

        public LibroViewModel LibroVM { get; set; }
        public AgregarViewModel AgregarVM { get; set; }
        public ICommand CambiarVentanaCommand { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainViewModel()
        {
            CambiarVentanaCommand = new RelayCommand<object>(CambiarVentana);
            LibroVM = new LibroViewModel();
            AgregarVM = new AgregarViewModel();
            AgregarVM.Terminado += () => CambiarVentana(LibroVM);
            VentanaActual = LibroVM;
        }

        public void CambiarVentana(object? ventana)
        {
            if (ventana == LibroVM)
            {
                LibroVM.Cargar();
            }
            if (ventana == AgregarVM)
            {
                AgregarVM.Limpiar();
            }

            VentanaActual = ventana;
        }
    }
}