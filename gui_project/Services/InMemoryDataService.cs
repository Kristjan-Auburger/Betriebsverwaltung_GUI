using System.Collections.ObjectModel;
using gui_project.Models;

namespace gui_project.Services
{
    public class InMemoryDataService
    {
        private static readonly InMemoryDataService _instance = new InMemoryDataService();
        public static InMemoryDataService Instance => _instance;

        public ObservableCollection<Betrieb> Betriebe { get; } = new ObservableCollection<Betrieb>();

        private InMemoryDataService()
        {
        }

        // NEU: Interaktion hinzufügen
        public void AddInteraktion(Betrieb betrieb, Interaktion interaktion)
        {
            if (betrieb == null || interaktion == null)
                return;

            interaktion.Betrieb = betrieb;
            betrieb.Interaktionen.Add(interaktion);
        }
    }
}
