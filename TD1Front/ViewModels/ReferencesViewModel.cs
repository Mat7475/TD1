using System.ComponentModel;
using System.Runtime.CompilerServices;
using TD1Front.Models.DTOs;
using TD1Front.Service.Interface;

namespace TD1Front.ViewModels
{
    public class ReferencesViewModel : INotifyPropertyChanged
    {
        private readonly IWebService<MarqueDto> _marqueService;
        private readonly IWebService<TypeProduitDto> _typeProduitService;

        private IEnumerable<MarqueDto> _marques = new List<MarqueDto>();
        private IEnumerable<TypeProduitDto> _types = new List<TypeProduitDto>();
        private bool _afficherModal;
        private bool _isLoading;
        private int _selectedId;
        private string _selectedNom = string.Empty;
        private string _selectedType = string.Empty;
        private int _selectedNbProduits;

        public ReferencesViewModel(
            IWebService<MarqueDto> marqueService,
            IWebService<TypeProduitDto> typeProduitService)
        {
            _marqueService = marqueService;
            _typeProduitService = typeProduitService;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public IEnumerable<MarqueDto> Marques
        {
            get => _marques;
            set { _marques = value; OnPropertyChanged(); }
        }

        public IEnumerable<TypeProduitDto> Types
        {
            get => _types;
            set { _types = value; OnPropertyChanged(); }
        }

        public bool AfficherModal
        {
            get => _afficherModal;
            set { _afficherModal = value; OnPropertyChanged(); }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }

        public int SelectedId
        {
            get => _selectedId;
            set { _selectedId = value; OnPropertyChanged(); }
        }

        public string SelectedNom
        {
            get => _selectedNom;
            set { _selectedNom = value; OnPropertyChanged(); }
        }

        public string SelectedType
        {
            get => _selectedType;
            set { _selectedType = value; OnPropertyChanged(); }
        }

        public int SelectedNbProduits
        {
            get => _selectedNbProduits;
            set { _selectedNbProduits = value; OnPropertyChanged(); }
        }

        // Methods
        public async Task InitialiserAsync()
        {
            IsLoading = true;
            try
            {
                Marques = await _marqueService.GetAllAsync();
                Types = await _typeProduitService.GetAllAsync();
            }
            finally
            {
                IsLoading = false;
            }
        }

        public void OuvrirModalMarque(int id, string nom, int nbProduits)
        {
            SelectedId = id;
            SelectedNom = nom;
            SelectedType = "marque";
            SelectedNbProduits = nbProduits;
            AfficherModal = true;
        }

        public void OuvrirModalType(int id, string nom, int nbProduits)
        {
            SelectedId = id;
            SelectedNom = nom;
            SelectedType = "type";
            SelectedNbProduits = nbProduits;
            AfficherModal = true;
        }

        public void FermerModal()
        {
            AfficherModal = false;
            SelectedId = 0;
            SelectedNom = string.Empty;
            SelectedType = string.Empty;
            SelectedNbProduits = 0;
        }

        public async Task<bool> ConfirmerSuppressionAsync()
        {
            try
            {
                if (SelectedType == "marque")
                {
                    await _marqueService.DeleteAsync(SelectedId);
                    Marques = await _marqueService.GetAllAsync();
                }
                else if (SelectedType == "type")
                {
                    await _typeProduitService.DeleteAsync(SelectedId);
                    Types = await _typeProduitService.GetAllAsync();
                }

                FermerModal();
                return true;
            }
            catch
            {
                return false;
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}