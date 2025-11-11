using System;

namespace gui_project.Models
{
    public class Interaktion
    {
        public DateTime Datum { get; set; }
        public string Status { get; set; }
        public string Kommentar { get; set; }

        // später: Verknüpfung zum Betrieb (z.B. BetriebId oder Firmenname)
        public string BetriebName { get; set; }
    }
}
