// <copyright file="TaxVstTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxPayments;

namespace FatturaFacile.UnitTests.TaxPayments;

/// <summary>Verrechnungssteuer arithmetic and field rules.</summary>
public sealed class TaxVstTests
{
    /// <summary>The tax is rounded to the cent, halves away from zero.</summary>
    /// <param name="gross">The gross benefit.</param>
    /// <param name="expected">The tax.</param>
    [Theory]
    [InlineData("10000", "3500")]
    [InlineData("0", "0")]
    [InlineData("0.10", "0.04")]
    [InlineData("1234.567", "432.10")]
    public void Tax_IsRoundedToTheCent(string gross, string expected) =>
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), TaxVstCalculator.Tax(decimal.Parse(gross, System.Globalization.CultureInfo.InvariantCulture), 35m));

    /// <summary>The deadlines follow the VStG periods and the days left turn negative.</summary>
    [Fact]
    public void Deadlines_FollowTheLaw()
    {
        var due = new DateOnly(2026, 3, 5);

        Assert.Equal(new DateOnly(2026, 4, 4), TaxVstCalculator.PaymentDeadline(due, 30));
        Assert.Equal(new DateOnly(2029, 12, 31), TaxVstCalculator.ClaimDeadline(due, 3));
        Assert.Equal(-1, TaxVstCalculator.DaysRemaining(due, due.AddDays(1)));
    }

    /// <summary>A declaration needs its form, due date and a positive gross amount.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declaration_RejectsBadFields()
    {
        var result = await new CreateTaxVstDeclarationCommandValidator().ValidateAsync(new CreateTaxVstDeclarationCommand
        {
            FormCode = "999",
            TaxYear = 1900,
            BenefitType = "gift",
            BeneficiaryCountry = "C1",
            GrossAmount = 0m,
        });

        var fields = result.Errors.Select(e => e.PropertyName).ToList();
        Assert.Equal(["form_code", "benefit_type", "tax_year", "beneficiary_country", "due_date", "gross_amount"], fields);
    }

    /// <summary>A claim without a declaration needs the due date and income.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Claim_RequiresBenefitDataWithoutDeclaration()
    {
        var validator = new CreateTaxVstRefundClaimCommandValidator();

        var missing = await validator.ValidateAsync(new CreateTaxVstRefundClaimCommand { ClaimYear = 3000, WithheldAmount = -1m });
        var linked = await validator.ValidateAsync(new CreateTaxVstRefundClaimCommand { DeclarationId = Guid.NewGuid() });

        Assert.Equal(["due_date", "gross_income", "claim_year", "withheld_amount"], missing.Errors.Select(e => e.PropertyName));
        Assert.True(linked.IsValid);
    }

    /// <summary>Payments, previews and list filters are checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task OtherRequests_AreChecked()
    {
        var grid = new FatturaFacile.Application.Grid.GridRequest();

        var pay = await new PayTaxVstDeclarationCommandValidator().ValidateAsync(new PayTaxVstDeclarationCommand());
        var refund = await new RefundTaxVstClaimCommandValidator().ValidateAsync(new RefundTaxVstClaimCommand { PaidOn = new DateOnly(2026, 1, 1), Amount = 0m });
        var preview = await new PreviewTaxVstQueryValidator().ValidateAsync(new PreviewTaxVstQuery { GrossAmount = -1m });
        var declarations = await new ListTaxVstDeclarationsQueryValidator().ValidateAsync(new ListTaxVstDeclarationsQuery(grid, "open", 1980));
        var claims = await new ListTaxVstRefundClaimsQueryValidator().ValidateAsync(new ListTaxVstRefundClaimsQuery(grid, "filed", 2026));

        Assert.Equal(["paid_on", "amount"], pay.Errors.Select(e => e.PropertyName));
        Assert.Equal(["amount"], refund.Errors.Select(e => e.PropertyName));
        Assert.Equal(["gross_amount", "due_date"], preview.Errors.Select(e => e.PropertyName));
        Assert.Equal(["status", "tax_year"], declarations.Errors.Select(e => e.PropertyName));
        Assert.True(claims.IsValid);
    }
}
