using System.Collections.ObjectModel;
using System.Linq;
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
                _selectedBetrieb = value;
                OnPropertyChanged();
            }
        }

        public BetriebAnzeigenViewModel()
        {
            // falls schon Betriebe da sind, ersten auswählen
            if (Betriebe.Any())
            {
                SelectedBetrieb = Betriebe.First();
            }
        }
    }
}
