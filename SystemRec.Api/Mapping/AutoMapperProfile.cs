using AutoMapper;
using SystemRec.Api.DTOs;
using SystemRec.Core.Domain.Entities;

namespace SystemRec.Api.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {

            CreateMap<Article, ArticleDto>()
                .ForMember(dest => dest.SpeculationLabel, opt => opt.MapFrom(src => src.Speculation.Label));

            CreateMap<ArticleDto, Article>()
                .ForMember(dest => dest.Speculation, opt => opt.Ignore());

            /////////////////

            CreateMap<Speculation, SpeculationDto>()
                .ForMember(dest => dest.UtilisateurNomPrenom,
               opt => opt.MapFrom(src => src.Utilisateur != null ? src.Utilisateur.NomPrenom : string.Empty));

            CreateMap<SpeculationDto, Speculation>()
                .ForMember(dest => dest.Utilisateur, opt => opt.Ignore());



            ////////////////////
            
            CreateMap<CentreSpeculation, CentreSpeculationDto>()
               .ForMember(dest => dest.CentreLabel, opt => opt.MapFrom(src => src.Centre != null ? src.Centre.Label : null))
               .ForMember(dest => dest.SpeculationLabel, opt => opt.MapFrom(src => src.Speculation != null ? src.Speculation.Label : null));

            CreateMap<CentreSpeculationDto, CentreSpeculation>()
                .ForMember(dest => dest.Centre, opt => opt.Ignore())
                .ForMember(dest => dest.Speculation, opt => opt.Ignore());


            ///////////////////////
            CreateMap<Usine, UsineDto>()
                .ForMember(dest => dest.UtilisateurNomPrenom, opt => opt.MapFrom(src => src.Utilisateur.NomPrenom));

            CreateMap<UsineDto, Usine>();

            ///////////////


            CreateMap<FicheReclamation, FicheReclamationDto>()
                .ForMember(dest => dest.CentreLabel, opt => opt.MapFrom(src => src.CentreSpeculation.Centre.Label))
                .ForMember(dest => dest.RecSousTypeLabel, opt => opt.MapFrom(src => src.RecSousType.TypeReclamation.Label))
                .ForMember(dest => dest.UsineName, opt => opt.MapFrom(src => src.Usine.NomUsine));

            CreateMap<FicheReclamationDto, FicheReclamation>();

            ///////////////


            CreateMap<RecSousType, RecSousTypeDto>()
                .ForMember(dest => dest.SousTypeLabel, opt => opt.MapFrom(src => src.SousType != null ? src.SousType.Label : null))
                .ForMember(dest => dest.TypeReclamationLabel, opt => opt.MapFrom(src => src.TypeReclamation != null ? src.TypeReclamation.Label : null));
           
            CreateMap<RecSousTypeDto, RecSousType>()
                 .ForMember(dest => dest.SousType, opt => opt.Ignore())
                 .ForMember(dest => dest.TypeReclamation, opt => opt.Ignore());

            ////////////////


            CreateMap<Messagerie, MessagerieDto>()
                       .ForMember(dest => dest.UtilisateurNom, opt => opt.MapFrom(src => src.Utilisateur != null ? src.Utilisateur.NomPrenom : null))
                       .ForMember(dest => dest.SpeculationLabel, opt => opt.MapFrom(src => src.Speculation != null ? src.Speculation.Label : null));

            CreateMap<MessagerieDto, Messagerie>()
             
                       .ForMember(dest => dest.Utilisateur, opt => opt.Ignore())
                       .ForMember(dest => dest.Speculation, opt => opt.Ignore());




        }
    }
}
