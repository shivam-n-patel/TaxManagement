using TaxManagement.BusinessLayer.Interfaces;
using TaxManagement.BusinessLayer.ViewModels;
using TaxManagement.Entities.Models;
using Microsoft.Extensions.Logging;
using TaxManagement.DataLayer.Interfaces;
using AutoMapper;

namespace TaxManagement.BusinessLayer.Services
{
    public class TaxService(ITaxRepository taxRepository, ILogger<TaxService> logger, IMapper mapper) : ITaxService
    {
        private readonly ILogger<TaxService> _logger = logger;
        private readonly ITaxRepository _taxRepository = taxRepository;
        private readonly IMapper _mapper = mapper;

        public async Task<TaxViewModel> CreateTaxAsync(TaxViewModel tax) => _mapper.Map<TaxViewModel>(await _taxRepository.CreateTax(_mapper.Map<Tax>(tax)));

        public async Task DeleteTaxByIdAsync(long id) => await _taxRepository.DeleteTaxById(id);

        public async Task<IEnumerable<TaxViewModel>> GetAllTaxesAsync() => _mapper.Map<IEnumerable<TaxViewModel>>(await _taxRepository.GetAllTaxes()).OrderByDescending(t => t.TaxFormId).ToList().Take(10);

        public async Task<TaxViewModel> GetTaxByIdAsync(long id) => _mapper.Map<TaxViewModel>(await _taxRepository.GetTaxById(id));

        public async Task<TaxViewModel> UpdateTaxAsync(TaxViewModel tax) => _mapper.Map<TaxViewModel>(await _taxRepository.UpdateTaxById(_mapper.Map<Tax>(tax)));

        public async Task DeleteAllTaxesAsync() => await _taxRepository.DeleteAllTaxes();
       
    }
}