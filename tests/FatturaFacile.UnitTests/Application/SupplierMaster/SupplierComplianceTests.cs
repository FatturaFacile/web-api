// <copyright file="SupplierComplianceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierMaster;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SupplierMaster;

/// <summary>The certificate rules and the purchasing and payment gates.</summary>
public sealed class SupplierComplianceTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    /// <summary>Required certificates that are absent or expired block; valid ones score.</summary>
    [Fact]
    public void Matrix_ReportsMissingAndExpired()
    {
        var expired = new SupplierDocument(Guid.NewGuid(), "durc");
        expired.Describe(reference: null, issuedAt: null, new DateOnly(2026, 1, 1), isMandatory: true, attachmentId: null, notes: null);

        var matrix = CertificationRules.Matrix([expired], "IT", new DateOnly(2026, 12, 1));
        var issues = CertificationRules.BlockingIssues(matrix);

        Assert.Contains(("certification_missing", "rc_insurance"), issues.Select(i => (i.Code, i.DocumentType)));
        Assert.Contains(("certification_expired", "durc"), issues.Select(i => (i.Code, i.DocumentType)));
        Assert.Equal(0m, CertificationRules.ValidityScore(matrix));
        Assert.Equal("CH", CertificationRules.Country(null, "CHE-1"));
        Assert.Equal("IT", CertificationRules.Country(null, null));
    }

    /// <summary>The warn default lets orders and payments pass.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Gates_PassWithTheWarnDefault()
    {
        var supplier = _harness.AddSupplier();

        await _harness.Service<SupplierPurchaseGate>().EnsureAsync(supplier.Id, SupplierMasterRules.CreateStage, null, CancellationToken.None);
        await _harness.Service<ISupplierComplianceGate>().AssertCanBePaidAsync(supplier.Id, CancellationToken.None);
    }

    /// <summary>The block mode refuses both, until an override covers the stage.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Gates_BlockUntilAnOverrideCoversTheStage()
    {
        var supplier = _harness.AddSupplier();
        _harness.Repository<SupplierRatingSettings>().Items.Add(new SupplierRatingSettings { BlockModeCreate = "block", BlockModePayment = "block" });
        var purchase = _harness.Service<SupplierPurchaseGate>();
        var payment = _harness.Service<ISupplierComplianceGate>();

        var order = await Record.ExceptionAsync(() => purchase.EnsureAsync(supplier.Id, SupplierMasterRules.CreateStage, null, CancellationToken.None));
        var blocked = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => payment.AssertCanBePaidAsync(supplier.Id, CancellationToken.None));
        _harness.Repository<SupplierPoOverride>().Items.Add(new SupplierPoOverride { SupplierId = supplier.Id, Actions = "create,payment", Reason = "urgent spare part" });
        await purchase.EnsureAsync(supplier.Id, SupplierMasterRules.CreateStage, null, CancellationToken.None);
        await payment.AssertCanBePaidAsync(supplier.Id, CancellationToken.None);

        Assert.NotNull(order);
        Assert.Equal(SupplierPaymentComplianceGate.BlockedCode, blocked.Code);
    }

    /// <inheritdoc/>
    public void Dispose() => _harness.Dispose();
}
