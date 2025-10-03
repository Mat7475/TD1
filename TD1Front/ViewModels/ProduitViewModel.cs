using System.ComponentModel;
using System.Runtime.CompilerServices;
using TD1Front.Models.DTOs;
using TD1Front.Service.Interface;

namespace TD1Front.ViewModels
{
    public class ProduitViewModel : INotifyPropertyChanged
    {
        private readonly IWebService<ProduitDto> _produitService;
        private readonly IWebService<ProduitDetailDto> _produitDetailService;
        private readonly IWebService<MarqueDto> _marqueService;
        private readonly IWebService<TypeProduitDto> _typeProduitService;

        private IEnumerable<ProduitDto> _produits = new List<ProduitDto>();
        private IEnumerable<MarqueDto> _marques = new List<MarqueDto>();
        private IEnumerable<TypeProduitDto> _types = new List<TypeProduitDto>();
        private ProduitDetailDto? _produitSelectionne;
        private bool _afficherModal;
        private bool _isLoading;
        private string _filterNom = string.Empty;
        private string _filterMarque = string.Empty;
        private string _filterType = string.Empty;

        public ProduitViewModel(
            IWebService<ProduitDto> produitService,
            IWebService<ProduitDetailDto> produitDetailService,
            IWebService<MarqueDto> marqueService,
            IWebService<TypeProduitDto> typeProduitService)
        {
            _produitService = produitService;
            _produitDetailService = produitDetailService;
            _marqueService = marqueService;
            _typeProduitService = typeProduitService;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        // Properties
        public IEnumerable<ProduitDto> Produits
        {
            get => _produits;
            set { _produits = value; OnPropertyChanged(); }
        }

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

        public ProduitDetailDto? ProduitSelectionne
        {
            get => _produitSelectionne;
            set { _produitSelectionne = value; OnPropertyChanged(); }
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

        public string FilterNom
        {
            get => _filterNom;
            set { _filterNom = value; OnPropertyChanged(); }
        }

        public string FilterMarque
        {
            get => _filterMarque;
            set { _filterMarque = value; OnPropertyChanged(); }
        }

        public string FilterType
        {
            get => _filterType;
            set { _filterType = value; OnPropertyChanged(); }
        }
        public async Task InitialiserAsync()
        {
            IsLoading = true;
            try
            {
                Produits = await _produitService.GetAllAsync();
                Marques = await _marqueService.GetAllAsync();
                Types = await _typeProduitService.GetAllAsync();
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task AppliquerFiltresAsync()
        {
            IsLoading = true;
            try
            {
                var parameters = new Dictionary<string, string?>
                {
                    { "str", string.IsNullOrWhiteSpace(FilterNom) ? null : FilterNom },
                    { "idMarque", string.IsNullOrEmpty(FilterMarque) ? null : FilterMarque },
                    { "idType", string.IsNullOrEmpty(FilterType) ? null : FilterType }
                };

                Produits = await _produitService.GetWithParamsAsync(parameters);
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task OuvrirModalAsync(int idProduit)
        {
            IsLoading = true;
            try
            {
                ProduitSelectionne = await _produitDetailService.GetByIdAsync(idProduit);
                AfficherModal = true;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public void FermerModal()
        {
            AfficherModal = false;
            ProduitSelectionne = null;
        }

        public async Task<bool> SupprimerProduitAsync()
        {
            if (ProduitSelectionne == null) return false;

            try
            {
                await _produitDetailService.DeleteAsync(ProduitSelectionne.IdProduit);
                FermerModal();
                await AppliquerFiltresAsync();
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