using AutoMapper;
using TD1.Models;
using TD1.Models.DTO;

namespace TD1.Mapper
{
    public class MappeurProfile : Profile
    {
        public MappeurProfile()
        {
            CreateMap<Produit, ProduitDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.TypeProduitsNav.Nom))
                .ForMember(dest => dest.Marque, opt => opt.MapFrom(src => src.MarqueNav.Nom))
                .ReverseMap();


            CreateMap<Produit, ProduitDetailDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.TypeProduitsNav.Nom))
                .ForMember(dest => dest.Stock, opt => opt.MapFrom(src => src.StockReel))
                .ForMember(dest => dest.Marque, opt => opt.MapFrom(src => src.MarqueNav.Nom))
                .ForMember(dest => dest.EnReappro, opt => opt.MapFrom(src => src.StockReel < src.StockMini)).ReverseMap();

            CreateMap<TypeProduit, TypeProduitDto>()
                .ForMember(dest => dest.NbProduits, opt => opt.MapFrom(src => src.Produits.Count))
                .ReverseMap();

            CreateMap<Marque, MarqueDto>()
                .ForMember(dest => dest.NbProduits, opt => opt.MapFrom(src => src.Produits.Count))
                .ReverseMap();

            CreateMap<Produit, ProduitPostDTO>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.TypeProduitsNav.Nom))
                .ForMember(dest => dest.Marque, opt => opt.MapFrom(src => src.MarqueNav.Nom));
            CreateMap<ProduitPostDTO, Produit>();
        }
    }
}