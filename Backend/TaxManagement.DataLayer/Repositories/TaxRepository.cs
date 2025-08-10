using TaxManagement.Entities.Models;
using TaxManagement.Infrastructure.DBContext;

using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using TaxManagement.DataLayer.Interfaces;
using TaxManagement.Exceptions;


namespace TaxManagement.DataLayer.Repositories
{
    public class TaxRepository(TaxDbContext dbContext, ILogger<TaxRepository> logger) : ITaxRepository
    {
        private readonly TaxDbContext _dbContext = dbContext;
        private readonly ILogger<TaxRepository> _logger = logger;

        public async Task<Tax> CreateTax(Tax tax)
        {

            _dbContext.Taxes.Add(tax);
            await _dbContext.SaveChangesAsync();
            return tax;
           
        }

        public async Task DeleteAllTaxes()
        {
            _dbContext.Taxes.RemoveRange(_dbContext.Taxes);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteTaxById(long id)
        {
            var tax = await _dbContext.Taxes.FindAsync(id) ?? throw new TaxNotFoundException("Tax Record with Id " +id+ " not found.");
            _dbContext.Taxes.Remove(tax);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Tax>> GetAllTaxes() =>  await _dbContext.Taxes.ToListAsync();
        public async Task<Tax> GetTaxById(long id) => await _dbContext.Taxes.FindAsync(id) ?? throw new TaxNotFoundException($"Tax Record with Id {id} not found.");
      


        public async Task<Tax> UpdateTaxById(Tax tax)
        {
            var exisitingTax = await _dbContext.Taxes.FindAsync(tax.TaxFormId) ?? throw new TaxNotFoundException($"Tax Record with Id {tax.TaxFormId} not found.");

            exisitingTax.FormType = tax.FormType;
            exisitingTax.FilingDate = tax.FilingDate;
            exisitingTax.TotalTaxAmount = tax.TotalTaxAmount;
            exisitingTax.UserId = tax.UserId;

            _dbContext.Taxes.Update(exisitingTax);
            await _dbContext.SaveChangesAsync();
            return exisitingTax;
        }
    }
}