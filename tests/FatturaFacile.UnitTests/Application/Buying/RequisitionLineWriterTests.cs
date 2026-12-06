// <copyright file="RequisitionLineWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionLineWriterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Replace_WritesTheLinesAndReturnsTheRoundedTotal()
    {
        var requisition = _harness.AddRequisition();
        IReadOnlyList<RequisitionLineInput> inputs =
        [
            RequisitionFixtures.LineInput("Chairs", 2.5m, 4.333m),
            RequisitionFixtures.LineInput(" Desk ", 1m, 100.005m),
        ];

        var total = await Writer().ReplaceAsync(requisition, inputs, legacy: false, CancellationToken.None);

        var lines = await Writer().ListAsync(requisition.Id, CancellationToken.None);
        Assert.Equal(110.84m, total);
        Assert.Equal(["Chairs", "Desk"], lines.Select(l => l.Description));
        Assert.Equal([1, 2], lines.Select(l => l.LineNumber));
        Assert.Equal([10.83m, 100.01m], lines.Select(l => l.EstimatedLineTotal));
        Assert.Equal((RequisitionLineStatuses.FreeText, "PCS", _harness.Tenant), (lines[0].ItemType, lines[0].UnitOfMeasure, lines[0].TenantId));
    }

    [Fact]
    public async Task Replace_RemovesTheLinesItReplaces()
    {
        var requisition = _harness.AddRequisition();
        _ = _harness.AddRequisitionLine(requisition, "Old 1");
        _ = _harness.AddRequisitionLine(requisition, "Old 2");
        var other = _harness.AddRequisition();
        _ = _harness.AddRequisitionLine(other, "Keep");

        _ = await Writer().ReplaceAsync(requisition, [RequisitionFixtures.LineInput("New")], legacy: false, CancellationToken.None);

        Assert.Equal(["New"], (await Writer().ListAsync(requisition.Id, CancellationToken.None)).Select(l => l.Description));
        Assert.Equal(["Keep"], (await Writer().ListAsync(other.Id, CancellationToken.None)).Select(l => l.Description));
    }

    [Fact]
    public async Task Replace_ACatalogItemFillsTheBlanksFromTheResolver()
    {
        var requisition = _harness.AddRequisition();
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id, "PN-1", "Bolt");
        _ = _harness.AddPrice(catalog.Id, 7m);
        var input = new RequisitionLineInput(null, catalog.Id, null, null, null, 3m, null, null, null, null);

        var total = await Writer().ReplaceAsync(requisition, [input], legacy: false, CancellationToken.None);

        var line = Assert.Single(await Writer().ListAsync(requisition.Id, CancellationToken.None));
        Assert.Equal(21m, total);
        Assert.Equal((RequisitionLineStatuses.CatalogItem, "Bolt", 7m, catalog.Id, supplier.Id), (line.ItemType, line.Description, line.EstimatedUnitPrice, line.SupplierCatalogId, line.SuggestedSupplierId));
    }

    [Fact]
    public async Task Replace_TheRequestWinsOverTheResolvedValues()
    {
        var requisition = _harness.AddRequisition();
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id, "PN-1", "Bolt");
        _ = _harness.AddPrice(catalog.Id, 7m);
        var (otherCatalog, otherSupplier) = (_harness.AddCatalog(supplier.Id, "PN-2", "Nut"), _harness.AddSupplier("SUP-2"));
        var input = new RequisitionLineInput(RequisitionLineStatuses.CatalogItem, catalog.Id, otherCatalog.Id, otherSupplier.Id, "Own text", 1m, "BOX", 2m, null, null);

        _ = await Writer().ReplaceAsync(requisition, [input], legacy: false, CancellationToken.None);

        var line = Assert.Single(await Writer().ListAsync(requisition.Id, CancellationToken.None));
        Assert.Equal(("Own text", "BOX", 2m, otherCatalog.Id, otherSupplier.Id), (line.Description, line.UnitOfMeasure, line.EstimatedUnitPrice, line.SupplierCatalogId, line.SuggestedSupplierId));
    }

    [Fact]
    public async Task Replace_AnUnknownCatalogItemIsAValidationError()
    {
        _harness.Products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var requisition = _harness.AddRequisition();

        var error = await Assert.ThrowsAsync<ValidationException>(() => Writer().ReplaceAsync(requisition, [RequisitionFixtures.LineInput(catalogItem: Guid.NewGuid())], legacy: false, CancellationToken.None));

        Assert.Equal("lines.0.catalog_item_id", Assert.Single(error.Errors).PropertyName);
    }

    [Fact]
    public async Task Replace_TheLegacyVocabularyDoesNotResolveCatalogItems()
    {
        _harness.Products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var requisition = _harness.AddRequisition();

        var total = await Writer().ReplaceAsync(requisition, [RequisitionFixtures.LineInput(quantity: 2m, unitPrice: 3m, catalogItem: Guid.NewGuid())], legacy: true, CancellationToken.None);

        Assert.Equal(6m, total);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task Replace_ALineWithoutDescriptionIsAValidationError(string? description)
    {
        var requisition = _harness.AddRequisition();

        var error = await Assert.ThrowsAsync<ValidationException>(() => Writer().ReplaceAsync(requisition, [RequisitionFixtures.LineInput(description)], legacy: false, CancellationToken.None));

        Assert.Equal("lines.0.description", Assert.Single(error.Errors).PropertyName);
    }

    [Fact]
    public async Task Replace_ACatalogueEntryOfAnotherTenantIsAValidationError()
    {
        var requisition = _harness.AddRequisition();
        var input = new RequisitionLineInput(null, null, Guid.NewGuid(), null, "Chairs", 1m, null, 1m, null, null);

        var error = await Assert.ThrowsAsync<ValidationException>(() => Writer().ReplaceAsync(requisition, [RequisitionFixtures.LineInput(), input], legacy: false, CancellationToken.None));

        Assert.Equal("lines.1.supplier_catalog_id", Assert.Single(error.Errors).PropertyName);
    }

    [Fact]
    public async Task Replace_ASuggestedSupplierOfAnotherTenantIsAValidationError()
    {
        var requisition = _harness.AddRequisition();
        var input = new RequisitionLineInput(null, null, null, Guid.NewGuid(), "Chairs", 1m, null, 1m, null, null);

        var error = await Assert.ThrowsAsync<ValidationException>(() => Writer().ReplaceAsync(requisition, [input], legacy: false, CancellationToken.None));

        Assert.Equal("lines.0.suggested_supplier_id", Assert.Single(error.Errors).PropertyName);
    }

    [Fact]
    public async Task Replace_NullArguments_Throw()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().ReplaceAsync(null!, [], legacy: false, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().ReplaceAsync(_harness.AddRequisition(), null!, legacy: false, CancellationToken.None));
    }

    private RequisitionLineWriter Writer() => _harness.Service<RequisitionLineWriter>();
}
