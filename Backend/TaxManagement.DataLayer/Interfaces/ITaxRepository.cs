using TaxManagement.Entities.Models;

namespace TaxManagement.DataLayer.Interfaces
{
    public interface ITaxRepository
    {
        Task<Tax> CreateTax(Tax tax);
        Task DeleteTaxById(long id);
        Task<IEnumerable<Tax>> GetAllTaxes();
        Task<Tax> GetTaxById(long id);
        Task<Tax> UpdateTaxById(Tax tax);
        Task DeleteAllTaxes();
        
    }
}