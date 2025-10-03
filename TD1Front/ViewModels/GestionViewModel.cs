using System.ComponentModel;
using System.Runtime.CompilerServices;
using TD1Front.Models.DTOs;
using TD1Front.Models.Entities;
using TD1Front.Service.Interface;

namespace TD1Front.ViewModels
{
    public class GestionViewModel : INotifyPropertyChanged
    {
        private readonly IWebService<ProduitPostDTO> _produitService;
        private readonly IWebService<Marque> _marqueService;
        private readonly IWebService<TypeProduit> _typeProduitService;

        private IEnumerable<Marque> _marques = new List<Marque>();
        private IEnumerable<TypeProduit> _types = new List<TypeProduit>();
        private bool _isLoading;
        private ProduitPostDTO _nouveauProduit = new();
        private Marque _nouvelleMarque = new();
        private TypeProduit _nouveauType = new();

        public GestionViewModel(
            IWebService<ProduitPostDTO> produitService,
            IWebService<Marque> marqueService,
            IWebService<TypeProduit> typeProduitService)
        {
            _produitService = produitService;
            _marqueService = marqueService;
            _typeProduitService = typeProduitService;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public IEnumerable<Marque> Marques
        {
            get => _marques;
            set { _marques = value; OnPropertyChanged(); }
        }

        public IEnumerable<TypeProduit> Types
        {
            get => _types;
            set { _types = value; OnPropertyChanged(); }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }

        public ProduitPostDTO NouveauProduit
        {
            get => _nouveauProduit;
            set { _nouveauProduit = value; OnPropertyChanged(); }
        }

        public Marque NouvelleMarque
        {
            get => _nouvelleMarque;
            set { _nouvelleMarque = value; OnPropertyChanged(); }
        }

        public TypeProduit NouveauType
        {
            get => _nouveauType;
            set { _nouveauType = value; OnPropertyChanged(); }
        }

        public async Task InitialiserAsync()
        {
            await ChargerDonneesAsync();
        }

        private async Task ChargerDonneesAsync()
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

        public async Task<bool> AjouterProduitAsync()
        {
            try
            {
                await _produitService.CreateAsync(NouveauProduit);
                NouveauProduit = new ProduitPostDTO();
                await ChargerDonneesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> AjouterMarqueAsync()
        {
            try
            {
                await _marqueService.CreateAsync(NouvelleMarque);
                NouvelleMarque = new Marque();
                await ChargerDonneesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> AjouterTypeAsync()
        {
            try
            {
                await _typeProduitService.CreateAsync(NouveauType);
                NouveauType = new TypeProduit();
                await ChargerDonneesAsync();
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