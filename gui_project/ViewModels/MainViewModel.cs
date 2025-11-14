using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Text;
using gui_project.Views;
using gui_project.Services;



namespace gui_project.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly InMemoryDataService _dataService = InMemoryDataService.Instance;

        private UserControl _currentView;

        public UserControl CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public ICommand ShowHomeCommand { get; }
        public ICommand ShowBetriebAnlegenCommand { get; }
        public ICommand ShowBetriebAnzeigenCommand { get; }   // NEU
        public ICommand DebugBetriebeCommand { get; }




        public MainViewModel()
        {
            ShowHomeCommand = new RelayCommand(_ => CurrentView = new HomeView());
            ShowBetriebAnlegenCommand = new RelayCommand(_ => CurrentView = new BetriebAnlegenView());
            ShowBetriebAnzeigenCommand = new RelayCommand(_ => CurrentView = new BetriebAnzeigenView()); // NEU
            DebugBetriebeCommand = new RelayCommand(_ => ZeigeDebugBetriebe());


            CurrentView = new HomeView();
        }

        private void ZeigeDebugBetriebe()
        {
            if (_dataService.Betriebe.Count == 0)
            {
                MessageBox.Show("Es wurden noch keine Betriebe gespeichert.",
                                "Debug",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("Gespeicherte Betriebe:");
            sb.AppendLine();

            foreach (var b in _dataService.Betriebe)
            {
                sb.AppendLine($"- {b.Firmenname} ({b.Plz} {b.Ort})");
            }

            MessageBox.Show(sb.ToString(), "Debug Betriebe",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
        }

    }
}
