// <copyright file="ApprovalMatrixValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ApprovalMatrixValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Procurement_RequiresTheTargetTheNameAndTheTiers()
    {
        var errors = await _harness.ValidateAsync(new CreateProcurementApprovalMatrixCommand(new ApprovalMatrixInput()));

        Assert.Equal(["name", "target", "tiers"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Invoice_DoesNotAskForATarget()
    {
        var errors = await _harness.ValidateAsync(new CreateInvoiceApprovalMatrixCommand(new ApprovalMatrixInput()));

        Assert.Equal(["name", "tiers"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Procurement_AcceptsAValidMatrix()
    {
        var input = Valid("purchase_requisition", Tier());

        var errors = await _harness.ValidateAsync(new CreateProcurementApprovalMatrixCommand(input));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Procurement_RejectsAnUnknownTargetAndTheInvoiceTarget()
    {
        var unknown = await _harness.ValidateAsync(new CreateProcurementApprovalMatrixCommand(Valid("bogus", Tier())));
        var invoice = await _harness.ValidateAsync(new CreateProcurementApprovalMatrixCommand(Valid("passive_invoice", Tier())));

        Assert.Equal(["The selected target is invalid."], unknown["target"]);
        Assert.Equal(["The selected target is invalid."], invoice["target"]);
    }

    [Fact]
    public async Task Procurement_RejectsTooLongNamesAndEmptyTierLists()
    {
        var input = Valid("purchase_order") with { Name = Opt.S(new string('n', 256)) };

        var errors = await _harness.ValidateAsync(new CreateProcurementApprovalMatrixCommand(input));

        Assert.Equal(["The name field must not be greater than 255 characters."], errors["name"]);
        Assert.Equal(["The tiers field must have at least 1 items."], errors["tiers"]);
    }

    [Theory]
    [InlineData(0, "The tiers.0.tier level field must be at least 1.")]
    [InlineData(21, "The tiers.0.tier level field must not be greater than 20.")]
    [InlineData(null, "The tiers.0.tier level field is required.")]
    public async Task Tier_ChecksTheLevelRange(int? level, string message)
    {
        var errors = await _harness.ValidateAsync(new CreateInvoiceApprovalMatrixCommand(Valid(null, Tier() with { TierLevel = level })));

        Assert.Equal([message], errors["tiers.0.tier_level"]);
    }

    [Fact]
    public async Task Tier_ChecksTheApprover()
    {
        var missing = await _harness.ValidateAsync(new CreateInvoiceApprovalMatrixCommand(Valid(null, Tier() with { ApproverType = null, ApproverValue = " " })));
        var invalid = await _harness.ValidateAsync(new CreateInvoiceApprovalMatrixCommand(Valid(null, Tier() with { ApproverType = "group", ApproverValue = new string('v', 256) })));

        Assert.Equal(["tiers.0.approver_type", "tiers.0.approver_value"], missing.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["tiers.0.approver_type", "tiers.0.approver_value"], invalid.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Tier_ChecksTheThresholds()
    {
        var negative = await _harness.ValidateAsync(new CreateInvoiceApprovalMatrixCommand(Valid(null, Tier() with { ThresholdMin = -1m, ThresholdMax = -2m })));
        var decimals = await _harness.ValidateAsync(new CreateInvoiceApprovalMatrixCommand(Valid(null, Tier() with { ThresholdMin = 1.00001m, ThresholdMax = 5m })));
        var fine = await _harness.ValidateAsync(new CreateInvoiceApprovalMatrixCommand(Valid(null, Tier() with { ThresholdMin = 0m, ThresholdMax = 1.2345m })));

        Assert.Equal(["tiers.0.threshold_max", "tiers.0.threshold_min"], negative.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["tiers.0.threshold_min"], decimals.Keys);
        Assert.Empty(fine);
    }

    [Theory]
    [InlineData("EU", true)]
    [InlineData("E1R", true)]
    [InlineData(" ", false)]
    [InlineData("chf", false)]
    public async Task Tier_ChecksTheCurrencyOnlyForProcurement(string currency, bool invalid)
    {
        var tier = Tier() with { Currency = currency };

        var errors = await _harness.ValidateAsync(new CreateProcurementApprovalMatrixCommand(Valid("purchase_order", tier)));
        var invoice = await _harness.ValidateAsync(new CreateInvoiceApprovalMatrixCommand(Valid(null, tier)));

        Assert.Equal(invalid, errors.ContainsKey("tiers.0.currency"));
        Assert.Empty(invoice);
    }

    [Fact]
    public async Task Tier_AUserApproverMustBeAMemberOfTheCompany()
    {
        var member = Guid.NewGuid();
        _ = _harness.AddMember(member);
        var stranger = Guid.NewGuid();

        var ok = await _harness.ValidateAsync(new CreateInvoiceApprovalMatrixCommand(Valid(null, Tier() with { ApproverType = "user", ApproverValue = member.ToString() })));
        var notMember = await _harness.ValidateAsync(new CreateInvoiceApprovalMatrixCommand(Valid(null, Tier() with { ApproverType = "user", ApproverValue = stranger.ToString() })));
        var notGuid = await _harness.ValidateAsync(new CreateInvoiceApprovalMatrixCommand(Valid(null, Tier() with { ApproverType = "user", ApproverValue = "not-a-guid" })));

        Assert.Empty(ok);
        Assert.Equal(["This user is not a member of the company."], notMember["tiers.0.approver_value"]);
        Assert.Equal(["This user is not a member of the company."], notGuid["tiers.0.approver_value"]);
    }

    [Fact]
    public async Task Tier_AUserApproverWithoutATenantIsNotAMember()
    {
        _harness.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);

        var errors = await _harness.ValidateAsync(new CreateInvoiceApprovalMatrixCommand(Valid(null, Tier() with { ApproverType = "user", ApproverValue = Guid.NewGuid().ToString() })));

        Assert.Contains("tiers.0.approver_value", errors.Keys);
    }

    private static ApprovalMatrixTierInput Tier() => new(1, "role", "admin", 0m, 1000m, "EUR");

    private static ApprovalMatrixInput Valid(string? target, params ApprovalMatrixTierInput[] tiers) => new()
    {
        Target = Opt.S(target),
        Name = Opt.S("Big spend"),
        Tiers = new Optional<IReadOnlyList<ApprovalMatrixTierInput>?>(tiers),
    };
}
