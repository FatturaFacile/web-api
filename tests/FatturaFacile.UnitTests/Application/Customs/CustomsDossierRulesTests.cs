// <copyright file="CustomsDossierRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Customs.TradeCompliance;
using FatturaFacile.Domain.Customs;

namespace FatturaFacile.UnitTests.Application.Customs;

/// <summary>The arithmetic, access rule and validators of the dossiers.</summary>
public sealed class CustomsDossierRulesTests
{
    /// <summary>Indirect costs reduce the result but not the contribution margin.</summary>
    [Fact]
    public void Profitability_SeparatesDirectAndIndirectCosts()
    {
        var profit = CustomsDossierCalculator.Profitability(
            "CHF",
            [
                Charge(CustomsChargeKinds.Revenue, 200m),
                Charge(CustomsChargeKinds.Cost, 50m),
                Charge(CustomsChargeKinds.Cost, 30m, direct: false),
            ]);

        Assert.Equal(150m, profit.ContributionMargin);
        Assert.Equal(120m, profit.Result);
        Assert.Equal(60m, profit.MarginPercent);
        Assert.Equal(0m, CustomsDossierCalculator.Profitability("CHF", []).MarginPercent);
    }

    /// <summary>Only the last version counts, a refund is negative and uncharged amounts are ignored.</summary>
    [Fact]
    public void BillingCheck_ComparesTheLatestDecisions()
    {
        var latest = CustomsDossierCalculator.Latest(
        [
            Decision("A", CustomsAssessmentDocumentTypes.CustomsDuties, 1, duty: 10m),
            Decision("A", CustomsAssessmentDocumentTypes.CustomsDuties, 2, duty: 12m),
            Decision("A", CustomsAssessmentDocumentTypes.RefundCustomsDuties, 1, duty: 2m),
            Decision("A", CustomsAssessmentDocumentTypes.Vat, 1, vat: 8m),
            Decision("B", CustomsAssessmentDocumentTypes.RefundVat, 1, vat: 3m) with { AmountNotCharged = true },
        ]);

        var check = CustomsDossierCalculator.BillingCheck([Charge(CustomsChargeKinds.Revenue, 10m, category: CustomsChargeCategories.Duty)], latest);

        Assert.False(check.Matches);
        Assert.Equal(10m, check.Lines[0].Assessed);
        Assert.True(check.Lines[0].Matches);
        Assert.Equal(-8m, check.Lines[1].Difference);
    }

    /// <summary>Finance and the customs desk see costs, others only with the permission.</summary>
    /// <param name="role">The role.</param>
    /// <param name="permission">The permission.</param>
    /// <param name="expected">The answer.</param>
    [Theory]
    [InlineData("owner", "", true)]
    [InlineData("customs", "", true)]
    [InlineData("member", "customs.profitability", true)]
    [InlineData("member", "customs.read", false)]
    public void ProfitabilityGate_FollowsRoleAndPermission(string role, string permission, bool expected) =>
        Assert.Equal(expected, CustomsProfitabilityGate.Allows(role, [permission]));

    /// <summary>Opening needs the main fields and no status.</summary>
    [Fact]
    public void Validators_ReportMissingAndWrongFields()
    {
        var open = new SaveCustomsDossierCommandValidator().Validate(new SaveCustomsDossierCommand { Status = new("open") });
        var charge = new AddCustomsDossierChargeCommandValidator().Validate(new AddCustomsDossierChargeCommand { Id = Guid.NewGuid(), Kind = new("gift"), Category = new("none") });
        var file = new StoreCustomsDossierDocumentCommandValidator().Validate(new StoreCustomsDossierDocumentCommand(Guid.NewGuid(), "a.exe", new byte[] { 1 }, "photo"));
        var summary = new GetCustomsDossierMonthlySummaryQueryValidator().Validate(new GetCustomsDossierMonthlySummaryQuery(null, 1999, 13));
        var invoice = new InvoiceCustomsDossierCommandValidator().Validate(new InvoiceCustomsDossierCommand());
        var accept = new AcceptCustomsShipmentRequestCommandValidator().Validate(new AcceptCustomsShipmentRequestCommand());
        var delivery = new AddCustomsDossierDeliveryCommandValidator().Validate(new AddCustomsDossierDeliveryCommand());

        Assert.Equal(5, open.Errors.Count);
        Assert.Equal(4, charge.Errors.Count);
        Assert.Equal(2, file.Errors.Count);
        Assert.Equal(3, summary.Errors.Count);
        _ = Assert.Single(invoice.Errors);
        _ = Assert.Single(accept.Errors);
        _ = Assert.Single(delivery.Errors);
    }

    private static CustomsDossierCharge Charge(string kind, decimal amount, bool direct = true, string category = CustomsChargeCategories.Other) =>
        new() { Kind = kind, Amount = amount, IsDirect = direct, Category = category };

    private static CustomsAssessmentSummaryDto Decision(string mrn, string type, int version, decimal duty = 0m, decimal vat = 0m) =>
        new(Guid.NewGuid(), Guid.NewGuid(), type, version) { Mrn = mrn, DutyAmount = duty, VatAmount = vat };
}
