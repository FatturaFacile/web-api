// <copyright file="IntrastatDeclarationCheckerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intrastat;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The checks that tell whether a declaration can be filed.</summary>
public sealed class IntrastatDeclarationCheckerTests
{
    /// <summary>A complete declaration of goods has no issues.</summary>
    [Fact]
    public void Check_AcceptsACompleteDeclaration()
    {
        var issues = IntrastatDeclarationChecker.Check(Declaration(), [Goods()]);

        Assert.Empty(issues);
    }

    /// <summary>A declaration without lines needs the special case of no transactions, and that case cannot have lines.</summary>
    [Fact]
    public void Check_ComparesTheSpecialCaseWithTheLines()
    {
        var empty = IntrastatDeclarationChecker.Check(Declaration(), []);
        var none = IntrastatDeclarationChecker.Check(Declaration(d => d.SpecialCaseCode = 1), []);
        var noneWithLines = IntrastatDeclarationChecker.Check(Declaration(d => d.SpecialCaseCode = 1), [Goods()]);

        Assert.Equal(["lines"], empty.Select(i => i.Field));
        Assert.Empty(none);
        Assert.Equal(["lines"], noneWithLines.Select(i => i.Field));
    }

    /// <summary>The obligated party and, for a delegated declaration, the delegate are required.</summary>
    [Fact]
    public void Check_RequiresTheParties()
    {
        var issues = IntrastatDeclarationChecker.Check(Declaration(d => (d.ObligatedVatNumber, d.SpecialCaseCode) = (null, 2)), [Goods()]);
        var named = IntrastatDeclarationChecker.Check(Declaration(d => (d.SpecialCaseCode, d.DelegateVatNumber) = (2, "10987654321")), [Goods()]);

        Assert.Equal(["obligated_vat_number", "delegate_vat_number"], issues.Select(i => i.Field));
        Assert.Empty(named);
    }

    /// <summary>The statistical data of the goods are required when the declaration carries them, the province for sales and the origin for purchases.</summary>
    [Fact]
    public void Check_RequiresTheStatisticalDataOfTheGoods()
    {
        var sales = IntrastatDeclarationChecker.Check(Declaration(d => d.IncludesStatisticalData = true), [Goods()]);
        var purchases = IntrastatDeclarationChecker.Check(Declaration(d => (d.IncludesStatisticalData, d.Flow) = (true, IntrastatFlows.Purchases)), [Goods()]);

        Assert.Equal(["lines.0.net_mass_kg", "lines.0.delivery_terms", "lines.0.transport_mode", "lines.0.province_code"], sales.Select(i => i.Field));
        Assert.Equal(["lines.0.net_mass_kg", "lines.0.delivery_terms", "lines.0.transport_mode", "lines.0.origin_country_code"], purchases.Select(i => i.Field));
    }

    /// <summary>The services need the data of the service and the invoice, and the VAT number of the partner in both flows.</summary>
    [Fact]
    public void Check_RequiresTheDataOfAService()
    {
        var service = new IntrastatDeclarationLine { Section = IntrastatSections.Services, PartnerCountryCode = "DE", AmountEur = 10 };

        var sales = IntrastatDeclarationChecker.Check(Declaration(), [service]);
        var purchases = IntrastatDeclarationChecker.Check(Declaration(d => d.Flow = IntrastatFlows.Purchases), [service]);

        Assert.Contains("lines.0.partner_vat_number", sales.Select(i => i.Field));
        Assert.Contains("lines.0.partner_vat_number", purchases.Select(i => i.Field));
        Assert.Equal(
            ["lines.0.partner_vat_number", "lines.0.service_code", "lines.0.supply_mode", "lines.0.payment_country_code", "lines.0.invoice_number", "lines.0.invoice_date"],
            sales.Select(i => i.Field));
    }

    /// <summary>The partner has to be in another member state, and the amount is positive unless the line cancels another.</summary>
    [Fact]
    public void Check_ChecksThePartnerAndTheAmount()
    {
        var us = Goods();
        us.PartnerCountryCode = "US";
        us.AmountEur = 0;
        var cancellation = Goods();
        cancellation.AmountEur = 0;
        cancellation.IsCancellation = true;
        var cancellationWithoutAmount = Goods();
        cancellationWithoutAmount.AmountEur = null;
        cancellationWithoutAmount.IsCancellation = true;

        var issues = IntrastatDeclarationChecker.Check(Declaration(), [us, cancellation, cancellationWithoutAmount]);

        Assert.Equal(["lines.0.partner_country_code", "lines.0.amount_eur", "lines.2.amount_eur"], issues.Select(i => i.Field));
    }

    /// <summary>The corrections need the sign, the year and the corrected month or quarter of the periodicity.</summary>
    [Fact]
    public void Check_RequiresTheDataOfACorrection()
    {
        var correction = Goods();
        correction.Section = IntrastatSections.GoodsCorrections;

        var monthly = IntrastatDeclarationChecker.Check(Declaration(), [correction]);
        var quarterly = IntrastatDeclarationChecker.Check(Declaration(d => d.Periodicity = IntrastatPeriodicities.Quarterly), [correction]);
        correction.Sign = "-";
        correction.CorrectedYear = 2026;
        correction.CorrectedMonth = 2;
        var complete = IntrastatDeclarationChecker.Check(Declaration(), [correction]);
        var quarterlyWithMonth = IntrastatDeclarationChecker.Check(Declaration(d => d.Periodicity = IntrastatPeriodicities.Quarterly), [correction]);

        Assert.Equal(["lines.0.sign", "lines.0.corrected_year", "lines.0.corrected_month"], monthly.Select(i => i.Field));
        Assert.Equal(["lines.0.sign", "lines.0.corrected_year", "lines.0.corrected_quarter"], quarterly.Select(i => i.Field));
        Assert.Empty(complete);
        Assert.Equal(["lines.0.corrected_quarter"], quarterlyWithMonth.Select(i => i.Field));
    }

    /// <summary>The issues become a validation failure keyed by field, with an optional prefix.</summary>
    [Fact]
    public void ToException_GroupsTheIssuesByField()
    {
        var issues = new[] { new IntrastatIssue("lines", "a"), new IntrastatIssue("lines", "b"), new IntrastatIssue("notes", "c") };

        var plain = IntrastatDeclarationChecker.ToException(issues);
        var prefixed = IntrastatDeclarationChecker.ToException(issues, "declaration_ids.0.");

        Assert.Equal(["a", "b"], plain.Errors["lines"]);
        Assert.Equal(["c"], plain.Errors["notes"]);
        Assert.Equal(["a", "b"], prefixed.Errors["declaration_ids.0.lines"]);
    }

    /// <summary>The arguments are required.</summary>
    [Fact]
    public void Check_RequiresItsArguments()
    {
        Assert.Throws<ArgumentNullException>(() => IntrastatDeclarationChecker.Check(null!, []));
        Assert.Throws<ArgumentNullException>(() => IntrastatDeclarationChecker.Check(Declaration(), null!));
        Assert.Throws<ArgumentNullException>(() => IntrastatDeclarationChecker.ToException(null!));
        Assert.Throws<ArgumentNullException>(() => IntrastatDeclarationChecker.ToException([], null!));
    }

    private static IntrastatDeclaration Declaration(Action<IntrastatDeclaration>? configure = null)
    {
        var declaration = new IntrastatDeclaration { Year = 2026, Period = 3, ReferenceNumber = 1, ObligatedVatNumber = "12345678901" };
        configure?.Invoke(declaration);
        return declaration;
    }

    private static IntrastatDeclarationLine Goods() => new()
    {
        Section = IntrastatSections.Goods,
        LineNumber = 1,
        PartnerCountryCode = "DE",
        PartnerVatNumber = "123456789",
        AmountEur = 1000,
        TransactionNatureA = "1",
        TransactionNatureB = "1",
        Cn8Code = "84713000",
    };
}
