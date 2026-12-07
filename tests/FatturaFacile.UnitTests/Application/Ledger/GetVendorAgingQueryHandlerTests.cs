// <copyright file="GetVendorAgingQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.GeneralLedgerBook;
using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Crm;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetVendorAgingQueryHandlerTests : IDisposable
{
    private readonly PayablesHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_AgesTheOpenSupplierInvoicesAsOfToday()
    {
        var supplier = _harness.AddSupplier("Acme");
        var other = _harness.AddSupplier("Beta");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m, due: "2026-04-05");
        _ = _harness.AddInvoice(other.Id, "B-1", 50m, due: "2027-04-05");

        var report = await Handler().Handle(new GetVendorAgingQuery(null, null), CancellationToken.None);

        Assert.Equal((PayablesHarness.Today, 183m), (report.AsOf, report.TotalOpen));
        Assert.Equal(["Acme", "Beta"], report.Suppliers.Select(s => s.SupplierName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Handle_HonoursTheDayAndTheSupplier()
    {
        var supplier = _harness.AddSupplier("Acme");
        var other = _harness.AddSupplier("Beta");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(other.Id, "B-1", 50m);

        var report = await Handler().Handle(new GetVendorAgingQuery(new DateOnly(2026, 3, 1), supplier.Id), CancellationToken.None);

        Assert.Equal((new DateOnly(2026, 3, 1), 122m), (report.AsOf, report.TotalOpen));
        Assert.Equal("Acme", Assert.Single(report.Suppliers).SupplierName);
    }

    [Fact]
    public async Task Handle_ASupplierThatIsNotAContactIsAValidationError()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(new GetVendorAgingQuery(null, Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(["supplier_id"], error.Errors.Keys);
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetVendorAgingQueryHandler Handler() =>
        new(_harness.Repository<Contact>(), _harness.Service<PayablesAgingReader>(), _harness.Calendar.Object);
}
