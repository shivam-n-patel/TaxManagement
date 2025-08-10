using TaxManagement.BusinessLayer.ViewModels;

namespace TaxManagement.BusinessLayer.Interfaces
{
    public interface ITaxService
    {
        Task<TaxViewModel> CreateTaxAsync(TaxViewModel tax);
        Task DeleteTaxByIdAsync(long id);
        Task<TaxViewModel> GetTaxByIdAsync(long id);
        Task<IEnumerable<TaxViewModel>> GetAllTaxesAsync();
        Task<TaxViewModel> UpdateTaxAsync(TaxViewModel tax);
        Task DeleteAllTaxesAsync();
    }
}