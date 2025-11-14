using System.Collections.ObjectModel;

namespace gui_project.Models
{
    public class Betrieb
    {
        public string Firmenname { get; set; }
        public string Strasse { get; set; }
        public string Plz { get; set; }
        public string Ort { get; set; }
        public string Ansprechpartner { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }

        // WICHTIG: Liste der Interaktionen
        public ObservableCollection<Interaktion> Interaktionen { get; }
            = new ObservableCollection<Interaktion>();
    }
}
