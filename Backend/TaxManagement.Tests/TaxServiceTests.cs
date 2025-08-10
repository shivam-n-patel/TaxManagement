using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using TaxManagement.BusinessLayer.Services;
using TaxManagement.BusinessLayer.ViewModels;
using TaxManagement.BusinessLayer.Mappings;
using TaxManagement.DataLayer.Interfaces;
using TaxManagement.Entities.Models;
using TaxManagement.Exceptions;

namespace TaxManagement.Tests
{
    // A small in-memory fake repository for testing TaxService logic.
    internal class FakeTaxRepository : ITaxRepository
    {
        private readonly List<Tax> _store = new();
        private long _nextId = 1;

        public Task<Tax> CreateTax(Tax tax)
        {
            tax.TaxFormId = _nextId++;
            _store.Add(Clone(tax));
            return Task.FromResult(Clone(tax));
        }

        public Task DeleteAllTaxes()
        {
            _store.Clear();
            return Task.CompletedTask;
        }

        public Task DeleteTaxById(long id)
        {
            var e = _store.FirstOrDefault(x => x.TaxFormId == id);
            if (e == null) throw new TaxNotFoundException($"Tax Record with Id {id} not found.");
            _store.Remove(e);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<Tax>> GetAllTaxes()
        {
            return Task.FromResult<IEnumerable<Tax>>(_store.Select(Clone).ToList());
        }

        public Task<Tax> GetTaxById(long id)
        {
            var e = _store.FirstOrDefault(x => x.TaxFormId == id) ?? throw new TaxNotFoundException($"Tax Record with Id {id} not found.");
            return Task.FromResult(Clone(e));
        }

        public Task<Tax> UpdateTaxById(Tax tax)
        {
            var ex = _store.FirstOrDefault(x => x.TaxFormId == tax.TaxFormId);
            if (ex == null) throw new TaxNotFoundException($"Tax Record with Id {tax.TaxFormId} not found.");
            ex.FormType = tax.FormType;
            ex.FilingDate = tax.FilingDate;
            ex.TotalTaxAmount = tax.TotalTaxAmount;
            ex.UserId = tax.UserId;
            return Task.FromResult(Clone(ex));
        }

        private Tax Clone(Tax t) =>
            new Tax
            {
                TaxFormId = t.TaxFormId,
                FormType = t.FormType,
                FilingDate = t.FilingDate,
                TotalTaxAmount = t.TotalTaxAmount,
                UserId = t.UserId
            };
    }

    public class TaxServiceTests
    {
        private readonly IMapper _mapper;
        private readonly FakeTaxRepository _fakeRepo;
        private readonly TaxService _service;

        public TaxServiceTests()
        {
            var cfg = new MapperConfiguration(cfg => cfg.AddProfile(new ModelMappers()));
            _mapper = cfg.CreateMapper();
            _fakeRepo = new FakeTaxRepository();
            _service = new TaxService(_fakeRepo, new NullLogger<TaxService>(), _mapper);
        }

        [Fact]
        public async Task CreateTax_ReturnsCreatedTaxViewModel()
        {
            var vm = new TaxViewModel
            {
                FormType = Entities.Enums.FormType.ITR1, // adjust if different
                FilingDate = DateTime.UtcNow,
                TotalTaxAmount = 2000.00m,
                UserId = 101
            };

            var created = await _service.CreateTaxAsync(vm);
            Assert.NotNull(created);
            Assert.True(created.TaxFormId > 0);
            Assert.Equal(2000.00m, created.TotalTaxAmount);
        }

        [Fact]
        public async Task GetAllTaxes_Returns_List()
        {
            await _service.DeleteAllTaxesAsync();
            await _service.CreateTaxAsync(new TaxViewModel { FormType = Entities.Enums.FormType.ITR1, FilingDate = DateTime.UtcNow, TotalTaxAmount = 2500M, UserId = 1 });
            await _service.CreateTaxAsync(new TaxViewModel { FormType = Entities.Enums.FormType.ITR2, FilingDate = DateTime.UtcNow, TotalTaxAmount = 3500M, UserId = 2 });

            var all = (await _service.GetAllTaxesAsync()).ToList();
            Assert.True(all.Count >= 2);
        }

        [Fact]
        public async Task UpdateTax_NonExisting_Throws_TaxNotFoundException()
        {
            var vm = new TaxViewModel
            {
                TaxFormId = 9999,
                FormType = Entities.Enums.FormType.ITR1,
                FilingDate = DateTime.UtcNow,
                TotalTaxAmount = 3333.33m,
                UserId = 50
            };

            await Assert.ThrowsAsync<TaxNotFoundException>(async () =>
            {
                await _service.UpdateTaxAsync(vm);
            });
        }

        [Fact]
        public async Task DeleteById_NonExisting_Throws_TaxNotFoundException()
        {
            await Assert.ThrowsAsync<TaxNotFoundException>(async () =>
            {
                await _service.DeleteTaxByIdAsync(123456789);
            });
        }
    }
}
