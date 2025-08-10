using AutoMapper;
using TaxManagement.Entities.Models;
using TaxManagement.BusinessLayer.ViewModels;

namespace TaxManagement.BusinessLayer.Mappings
{
    public class ModelMappers : Profile
    {
        public ModelMappers()
        {
            CreateMap<Tax, TaxViewModel>();
            CreateMap<TaxViewModel, Tax>();
        }
    }
}
