using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows.Input;
using gui_project.Models;
using gui_project.Services;

namespace gui_project.ViewModels
{
    public class BetriebAnzeigenViewModel : ViewModelBase
    {
        private readonly InMemoryDataService _dataService = InMemoryDataService.Instance;

        public ObservableCollection<Betrieb> Betriebe => _dataService.Betriebe;

        private Betrieb _selectedBetrieb;
        public Betrieb SelectedBetrieb
        {
            get => _selectedBetrieb;
            set
            {
                if (_selectedBetrieb != value)
                {
                    _selectedBetrieb = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Interaktionen));
                }
            }
        }

        private static readonly ObservableCollection<Interaktion> _emptyInteraktionen = new();
        public ObservableCollection<Interaktion> Interaktionen =>
            SelectedBetrieb?.Interaktionen ?? _emptyInteraktionen;

        // Eingabefelder
        private DateTime _neuesDatum = DateTime.Today;
        public DateTime NeuesDatum
        {
            get => _neuesDatum;
            set { _neuesDatum = value; OnPropertyChanged(); }
        }

        private string _neuerStatus;
        public string NeuerStatus
        {
            get => _neuerStatus;
            set { _neuerStatus = value; OnPropertyChanged(); }
        }

        private string _neuerKommentar;
        public string NeuerKommentar
        {
            get => _neuerKommentar;
            set { _neuerKommentar = value; OnPropertyChanged(); }
        }

        public ICommand AddInteraktionCommand { get; }

        public BetriebAnzeigenViewModel()
        {
            // Auf neue Betriebe reagieren
            _dataService.Betriebe.CollectionChanged += Betriebe_CollectionChanged;

            // Command immer ausführen lassen (für den Anfang ohne CanExecute-Logik)
            AddInteraktionCommand = new RelayCommand(_ => AddInteraktion());

            // Falls schon Betriebe existieren
            if (Betriebe.Any())
            {
                SelectedBetrieb = Betriebe.First();
            }
        }

        private void Betriebe_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (SelectedBetrieb == null && Betriebe.Any())
            {
                SelectedBetrieb = Betriebe.First();
            }
        }

        private void AddInteraktion()
        {
            if (SelectedBetrieb == null)
                return;

            var neue = new Interaktion
            {
                Datum = NeuesDatum,
                Status = NeuerStatus,
                Kommentar = NeuerKommentar,
                Betrieb = SelectedBetrieb
            };

            _dataService.AddInteraktion(SelectedBetrieb, neue);

            // Felder zurücksetzen
            NeuesDatum = DateTime.Today;
            NeuerStatus = string.Empty;
            NeuerKommentar = string.Empty;

            OnPropertyChanged(nameof(Interaktionen));
        }
    }
}
