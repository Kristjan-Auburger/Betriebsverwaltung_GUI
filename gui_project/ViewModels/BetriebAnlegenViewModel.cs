using System.Windows;
using System.Windows.Input;
using gui_project.Models;
using gui_project.Services;


namespace gui_project.ViewModels
{
    public class BetriebAnlegenViewModel : ViewModelBase
    {
        private readonly InMemoryDataService _dataService = InMemoryDataService.Instance;

        private string _firmenname;
        public string Firmenname
        {
            get => _firmenname;
            set { _firmenname = value; OnPropertyChanged(); }
        }

        private string _strasse;
        public string Strasse
        {
            get => _strasse;
            set { _strasse = value; OnPropertyChanged(); }
        }

        private string _plz;
        public string Plz
        {
            get => _plz;
            set { _plz = value; OnPropertyChanged(); }
        }

        private string _ort;
        public string Ort
        {
            get => _ort;
            set { _ort = value; OnPropertyChanged(); }
        }

        private string _ansprechpartner;
        public string Ansprechpartner
        {
            get => _ansprechpartner;
            set { _ansprechpartner = value; OnPropertyChanged(); }
        }

        private string _telefon;
        public string Telefon
        {
            get => _telefon;
            set { _telefon = value; OnPropertyChanged(); }
        }

        private string _email;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public ICommand SpeichernCommand { get; }
        public ICommand AbbrechenCommand { get; }

        public BetriebAnlegenViewModel()
        {
            SpeichernCommand = new RelayCommand(_ => Speichern(), _ => KannSpeichern());
            AbbrechenCommand = new RelayCommand(_ => Abbrechen());
        }

        private bool KannSpeichern()
        {
            // ganz einfach: Firmenname muss gesetzt sein
            return !string.IsNullOrWhiteSpace(Firmenname);
        }

        private void Speichern()
        {
            // neues Betrieb-Objekt aus den ViewModel-Daten bauen
            var neuerBetrieb = new Betrieb
            {
                Firmenname = Firmenname,
                Strasse = Strasse,
                Plz = Plz,
                Ort = Ort,
                Ansprechpartner = Ansprechpartner,
                Telefon = Telefon,
                Email = Email
            };

            // in unsere In-Memory-Liste speichern
            _dataService.Betriebe.Add(neuerBetrieb);

            MessageBox.Show(
                $"Betrieb '{Firmenname}' wurde gespeichert (InMemory).",
                "Gespeichert",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            // Felder leeren
            Abbrechen();
        }

        private void Abbrechen()
        {
            Firmenname = string.Empty;
            Strasse = string.Empty;
            Plz = string.Empty;
            Ort = string.Empty;
            Ansprechpartner = string.Empty;
            Telefon = string.Empty;
            Email = string.Empty;
        }
    }
}
