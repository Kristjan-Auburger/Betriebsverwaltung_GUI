using System;

namespace gui_project.Models
{
    public class Interaktion
    {
        public DateTime Datum { get; set; }
        public string Status { get; set; }
        public string Kommentar { get; set; }

        public Betrieb Betrieb { get; set; }
    }
}
