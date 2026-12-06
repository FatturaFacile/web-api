// <copyright file="ExpireSupplierQualificationsCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ExpireSupplierQualificationsCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ExpiresTheOrderableSuppliersWithALapsedMandatoryDocument()
    {
        var lapsed = _harness.AddSupplier("S1", "Lapsed");
        _ = _harness.AddDocument(lapsed.Id, "DURC", "2026-11-30", mandatory: true);
        var conditional = _harness.AddSupplier("S2", "Conditional", s => s.Qualify(SupplierQualificationStatuses.Conditional, null, TestDays.Of("2026-01-01")));
        _ = _harness.AddDocument(conditional.Id, "DURC", "2026-01-01", mandatory: true);
        var optional = _harness.AddSupplier("S3", "Optional");
        _ = _harness.AddDocument(optional.Id, "ISO", "2026-01-01", mandatory: false);
        var valid = _harness.AddSupplier("S4", "Valid");
        _ = _harness.AddDocument(valid.Id, "DURC", "2027-01-01", mandatory: true);
        var suspended = _harness.AddSupplier("S5", "Suspended", s => s.Qualify(SupplierQualificationStatuses.Suspended, null, TestDays.Of("2026-01-01")));
        _ = _harness.AddDocument(suspended.Id, "DURC", "2026-01-01", mandatory: true);

        var result = await _harness.Send(new ExpireSupplierQualificationsCommand());

        Assert.Equal(2, result.Expired);
        Assert.Equal(SupplierQualificationStatuses.Expired, lapsed.QualificationStatus);
        Assert.Equal(SupplierQualificationStatuses.Expired, conditional.QualificationStatus);
        Assert.Equal(SupplierQualificationStatuses.Qualified, optional.QualificationStatus);
        Assert.Equal(SupplierQualificationStatuses.Qualified, valid.QualificationStatus);
        Assert.Equal(SupplierQualificationStatuses.Suspended, suspended.QualificationStatus);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithoutLapsedDocumentsExpiresNothingAndDoesNotSave()
    {
        var supplier = _harness.AddSupplier();
        _ = _harness.AddDocument(supplier.Id, "DURC", "2027-01-01", mandatory: true);

        var result = await _harness.Send(new ExpireSupplierQualificationsCommand());

        Assert.Equal(0, result.Expired);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<ExpireSupplierQualificationsCommand, ExpiredQualificationsDto>().Handle(null!, CancellationToken.None));
}
