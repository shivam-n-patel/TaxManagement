using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using TaxManagement.Infrastructure.DBContext;
using TaxManagement.DataLayer.Repositories;
using TaxManagement.Entities.Models;
using Microsoft.Extensions.Logging.Abstractions;
using TaxManagement.Exceptions;

namespace TaxManagement.Tests
{
    public class TaxRepositoryTests : IDisposable
    {
        private readonly TaxDbContext _context;
        private readonly TaxRepository _repo;

        public TaxRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<TaxDbContext>()
                .UseInMemoryDatabase(databaseName: $"TaxDb_{Guid.NewGuid()}")
                .Options;

            _context = new TaxDbContext(options);
            // ensure DB created
            _context.Database.EnsureCreated();

            _repo = new TaxRepository(_context, new NullLogger<TaxRepository>());
        }

        [Fact]
        public async Task Create_Then_GetById_Works()
        {
            var tax = new Tax
            {
                FormType = Entities.Enums.FormType.ITR1, // pick an enum value existent in your project
                FilingDate = DateTime.UtcNow,
                TotalTaxAmount = 1500.50m,
                UserId = 1
            };

            var created = await _repo.CreateTax(tax);
            Assert.True(created.TaxFormId > 0);

            var fetched = await _repo.GetTaxById(created.TaxFormId);
            Assert.Equal(created.TaxFormId, fetched.TaxFormId);
            Assert.Equal(1500.50m, fetched.TotalTaxAmount);
        }

        [Fact]
        public async Task GetAll_Returns_All_Records()
        {
            // seed
            await _repo.DeleteAllTaxes();
            await _repo.CreateTax(new Tax { FormType = Entities.Enums.FormType.ITR1, FilingDate = DateTime.UtcNow, TotalTaxAmount = 2000m, UserId = 2 });
            await _repo.CreateTax(new Tax { FormType = Entities.Enums.FormType.ITR2, FilingDate = DateTime.UtcNow, TotalTaxAmount = 3000m, UserId = 3 });

            var all = (await _repo.GetAllTaxes()).ToList();
            Assert.True(all.Count >= 2);
        }

        [Fact]
        public async Task Update_NonExisting_Throws_TaxNotFoundException()
        {
            var t = new Tax
            {
                TaxFormId = 9999,
                FormType = Entities.Enums.FormType.ITR1,
                FilingDate = DateTime.UtcNow,
                TotalTaxAmount = 5000m,
                UserId = 9
            };

            await Assert.ThrowsAsync<TaxNotFoundException>(async () =>
            {
                await _repo.UpdateTaxById(t);
            });
        }

        [Fact]
        public async Task DeleteById_NonExisting_Throws_TaxNotFoundException()
        {
            await Assert.ThrowsAsync<TaxNotFoundException>(async () =>
            {
                await _repo.DeleteTaxById(123456789);
            });
        }

        [Fact]
        public async Task DeleteAll_Clears_Table()
        {
            await _repo.CreateTax(new Tax { FormType = Entities.Enums.FormType.ITR1, FilingDate = DateTime.UtcNow, TotalTaxAmount = 2000m, UserId = 2 });
            await _repo.DeleteAllTaxes();
            var all = (await _repo.GetAllTaxes()).ToList();
            Assert.Empty(all);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
