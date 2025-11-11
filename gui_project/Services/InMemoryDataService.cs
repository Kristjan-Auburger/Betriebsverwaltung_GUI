using System.Collections.ObjectModel;
using gui_project.Models;

namespace gui_project.Services
{
    public class InMemoryDataService
    {
        // Singleton-Instanz
        private static readonly InMemoryDataService _instance = new InMemoryDataService();
        public static InMemoryDataService Instance => _instance;

        // öffentlicher Zugriff auf die Betriebe-Liste
        public ObservableCollection<Betrieb> Betriebe { get; } = new ObservableCollection<Betrieb>();

        // privat, damit von außen keine neue Instanz erstellt wird
        private InMemoryDataService()
        {
        }
    }
}
