// <copyright file="GeneratePurchaseSuggestionsCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GeneratePurchaseSuggestionsCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_WithoutADemandSourceCreatesNothingAndStillSaves()
    {
        var result = await _harness.Send(new GeneratePurchaseSuggestionsCommand());

        Assert.Empty(result);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_PersistsAndPresentsTheGeneratedSuggestions()
    {
        var supplier = _harness.AddSupplier("A", "Alpha");
        var catalog = _harness.AddCatalog(supplier.Id, "A-1", "Bolt", c => c.SetInternalSku("SKU-1"));
        _ = _harness.AddPrice(catalog.Id, 5m);
        var generator = new PurchaseSuggestionGenerator(
            new StubPurchaseDemandSource(PurchaseSuggestionFixtures.Demand("n1", "SKU-1", 4m)),
            _harness.Service<SupplierOfferFinder>(),
            _harness.Repository<PurchaseSuggestion>(),
            _harness.TenantProvider.Object);
        var handler = new GeneratePurchaseSuggestionsCommandHandler(generator, _harness.Calendar.Object, _harness.UnitOfWork.Object);

        var result = await handler.Handle(new GeneratePurchaseSuggestionsCommand(), CancellationToken.None);

        var dto = Assert.Single(result);
        Assert.Equal(("4.0000", "5.0000", supplier.Id), (dto.Quantity, dto.UnitPrice, dto.SupplierId));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<GeneratePurchaseSuggestionsCommand, IReadOnlyList<PurchaseSuggestionDto>>().Handle(null!, CancellationToken.None));
}
