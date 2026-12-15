// <copyright file="SupplierOrderEligibilityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierOrderEligibilityTests : IDisposable
{
    private const string SupplierField = "supplier_id";

    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData(SupplierQualificationStatuses.Qualified)]
    [InlineData(SupplierQualificationStatuses.Conditional)]
    [InlineData(SupplierQualificationStatuses.Preferred)]
    public async Task Require_AcceptsAnOrderableSupplier(string qualification)
    {
        var supplier = _harness.AddOrderableSupplier(configure: s => s.Qualify(qualification, reviewDate: null, ProcurementHarness.DefaultToday));

        var error = await Record.ExceptionAsync(() => Eligibility().RequireAsync(supplier, CancellationToken.None));

        Assert.Null(error);
    }

    [Fact]
    public async Task Require_RefusesALockedSupplier()
    {
        var supplier = _harness.AddOrderableSupplier(configure: s => s.SetLocked(locked: true));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Eligibility().RequireAsync(supplier, CancellationToken.None));

        Assert.Contains("no order can be issued", Assert.Single(error.Errors[SupplierField]), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(SupplierStatuses.Suspended)]
    [InlineData(SupplierStatuses.Blocked)]
    public async Task Require_RefusesASuspendedOrBlockedSupplier(string status)
    {
        var supplier = _harness.AddOrderableSupplier(configure: s => _ = s.ChangeStatus(status));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Eligibility().RequireAsync(supplier, CancellationToken.None));

        Assert.Contains(status, Assert.Single(error.Errors[SupplierField]), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(SupplierQualificationStatuses.Prospect)]
    [InlineData(SupplierQualificationStatuses.Expired)]
    [InlineData(SupplierQualificationStatuses.Disqualified)]
    public async Task Require_RefusesASupplierWhoseQualificationCannotOrder(string qualification)
    {
        var supplier = _harness.AddOrderableSupplier(configure: s => s.Qualify(qualification, reviewDate: null, ProcurementHarness.DefaultToday));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Eligibility().RequireAsync(supplier, CancellationToken.None));

        Assert.Contains(qualification, Assert.Single(error.Errors[SupplierField]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Require_RefusesAnExpiredMandatoryDocument()
    {
        var supplier = _harness.AddOrderableSupplier();
        _ = _harness.AddDocument(supplier.Id, expires: "2026-11-30", mandatory: true);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Eligibility().RequireAsync(supplier, CancellationToken.None));

        Assert.Contains("expired", Assert.Single(error.Errors[SupplierField]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Require_IgnoresDocumentsThatAreFutureOptionalOrWithoutExpiry()
    {
        var supplier = _harness.AddOrderableSupplier();
        var other = _harness.AddOrderableSupplier("SUP-2");
        _ = _harness.AddDocument(supplier.Id, "DURC", "2026-12-01", mandatory: true);
        _ = _harness.AddDocument(supplier.Id, "ISO", "2026-01-01", mandatory: false);
        _ = _harness.AddDocument(supplier.Id, "ID", expires: null, mandatory: true);
        _ = _harness.AddDocument(other.Id, "OLD", "2025-01-01", mandatory: true);

        var error = await Record.ExceptionAsync(() => Eligibility().RequireAsync(supplier, CancellationToken.None));

        Assert.Null(error);
    }

    [Fact]
    public async Task Require_RefusesASupplierWithoutAContactRecord()
    {
        var supplier = _harness.AddSupplier();
        _harness.UnlinkContact(supplier);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Eligibility().RequireAsync(supplier, CancellationToken.None));

        Assert.Contains("no contact record", Assert.Single(error.Errors[SupplierField]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Require_RejectsANullSupplier() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Eligibility().RequireAsync(candidate: null!, CancellationToken.None));

    private SupplierOrderEligibility Eligibility() => _harness.Service<SupplierOrderEligibility>();
}
