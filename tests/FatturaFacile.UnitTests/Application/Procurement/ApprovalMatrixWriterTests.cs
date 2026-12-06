// <copyright file="ApprovalMatrixWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ApprovalMatrixWriterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData("purchase_order", "PURCHASE")]
    [InlineData("passive", "PASSIVE")]
    public void ProcurementCodePrefix_UppercasesAndKeepsAtMostEightCharacters(string target, string expected) =>
        Assert.Equal(expected, ApprovalMatrixWriter.ProcurementCodePrefix(target));

    [Fact]
    public void ProcurementCodePrefix_RejectsAMissingTarget() =>
        Assert.Throws<ArgumentNullException>(() => ApprovalMatrixWriter.ProcurementCodePrefix(null!));

    [Fact]
    public async Task Create_WritesTheMatrixTheCostCenterRuleAndTheTiersInLevelOrder()
    {
        var costCenter = Guid.NewGuid();
        var input = Input(costCenter, new ApprovalMatrixTierInput(2, "role", " owner ", 1000m, null, "chf"), new ApprovalMatrixTierInput(1, "role", "admin", 0m, 999.99999m, null));
        var writer = _harness.Service<ApprovalMatrixWriter>();

        var view = await writer.CreateAsync("PURCHASE", "Stored\\Type", input, withCurrency: true, CancellationToken.None);

        var matrix = Assert.Single(_harness.Repository<ApprovalMatrix>().Items);
        Assert.Same(matrix, view.Matrix);
        Assert.StartsWith("PURCHASE-", matrix.Code, StringComparison.Ordinal);
        Assert.Equal((_harness.Tenant, "Big spend", "Stored\\Type", true), (matrix.TenantId, matrix.Name, matrix.TargetEntityType, matrix.IsActive));
        Assert.Equal(costCenter, Assert.Single(_harness.Repository<ApprovalMatrixRule>().Items).CostCenterId);
        Assert.Equal(costCenter, view.CostCenterId);
        Assert.Equal([1, 2], view.Tiers.Select(t => t.TierLevel));
        Assert.Equal(("CHF", 1000m, null), (view.Tiers[1].Currency, view.Tiers[1].ThresholdMin, view.Tiers[1].ThresholdMax));
        Assert.Equal(2, _harness.Repository<ApprovalMatrixTier>().Items.Count);
        Assert.All(_harness.Repository<ApprovalMatrixTier>().Items, t => Assert.Equal(_harness.Tenant, t.TenantId));
        Assert.Equal("owner", view.Tiers[1].ApproverValue);
    }

    [Fact]
    public async Task Create_WithoutACostCenterWritesNoRule()
    {
        var writer = _harness.Service<ApprovalMatrixWriter>();

        var view = await writer.CreateAsync("PI", "Stored", Input(null, new ApprovalMatrixTierInput(1, "role", "admin", null, null, null)), withCurrency: false, CancellationToken.None);

        Assert.Empty(_harness.Repository<ApprovalMatrixRule>().Items);
        Assert.Null(view.CostCenterId);
    }

    [Fact]
    public async Task Create_ATierWithoutACurrencyTakesTheDefaultCurrencyOfTheTenant()
    {
        _ = _harness.UseTenantRecord("CHF");
        var writer = _harness.Service<ApprovalMatrixWriter>();

        var view = await writer.CreateAsync("PO", "Stored", Input(null, new ApprovalMatrixTierInput(1, "role", "admin", null, null, null), new ApprovalMatrixTierInput(2, "role", "admin", null, null, "eur")), withCurrency: true, CancellationToken.None);

        Assert.Equal(["CHF", "EUR"], view.Tiers.Select(t => t.Currency));
    }

    [Fact]
    public async Task Create_WithoutACurrencyAndWithoutATenantRecordLeavesTheCurrencyEmpty()
    {
        var writer = _harness.Service<ApprovalMatrixWriter>();

        var view = await writer.CreateAsync("PO", "Stored", Input(null, new ApprovalMatrixTierInput(1, "role", "admin", null, null, null)), withCurrency: true, CancellationToken.None);

        Assert.Null(view.Tiers[0].Currency);
    }

    [Fact]
    public async Task Create_InvoiceTiersNeverCarryACurrency()
    {
        _ = _harness.UseTenantRecord("CHF");
        var writer = _harness.Service<ApprovalMatrixWriter>();

        var view = await writer.CreateAsync("PI", "Stored", Input(null, new ApprovalMatrixTierInput(1, "role", "admin", null, null, "eur")), withCurrency: false, CancellationToken.None);

        Assert.Null(view.Tiers[0].Currency);
    }

    [Fact]
    public async Task Create_RejectsMissingArguments()
    {
        var writer = _harness.Service<ApprovalMatrixWriter>();
        var input = Input(null, new ApprovalMatrixTierInput(1, "role", "admin", null, null, null));

        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.CreateAsync(null!, "s", input, false, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.CreateAsync("p", null!, input, false, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.CreateAsync("p", "s", null!, false, CancellationToken.None));
    }

    private static ApprovalMatrixInput Input(Guid? costCenter, params ApprovalMatrixTierInput[] tiers) => new()
    {
        Name = Opt.S(" Big spend "),
        CostCenterId = ProcurementOpt.G(costCenter),
        Tiers = new Optional<IReadOnlyList<ApprovalMatrixTierInput>?>(tiers),
    };
}
