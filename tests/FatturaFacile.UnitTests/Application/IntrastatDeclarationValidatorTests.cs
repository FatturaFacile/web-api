// <copyright file="IntrastatDeclarationValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intrastat;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The checks that tell whether a list can be filed.</summary>
public sealed class IntrastatDeclarationValidatorTests
{
    /// <summary>Complete lists of every section have no issues.</summary>
    [Fact]
    public void Check_AcceptsCompleteLists()
    {
        var goodsCorrection = new IntrastatDeclarationLine
        {
            Section = IntrastatSections.GoodsCorrections,
            PartnerCountryCode = "DE",
            PartnerVatNumber = "123456789",
            AmountEur = 10,
            Sign = "-",
            CorrectedYear = 2025,
            CorrectedMonth = 2,
            TransactionNatureA = "1",
            Cn8Code = "84713000",
        };
        var cancellation = new IntrastatDeclarationLine
        {
            Section = IntrastatSections.ServicesCorrections,
            IsCancellation = true,
            CorrectedCustomsSection = "123456",
            CorrectedProtocolYear = 2025,
            CorrectedProtocolNumber = "12",
            CorrectedLineNumber = 1,
        };

        Assert.Empty(IntrastatDeclarationValidator.Check(Declaration(), [Goods(), goodsCorrection, Service(), cancellation]));
    }

    /// <summary>The header is checked field by field.</summary>
    [Fact]
    public void Check_ChecksTheHeader()
    {
        var declaration = Declaration(d =>
        {
            d.Flow = IntrastatFlows.Purchases;
            d.Periodicity = IntrastatPeriodicities.Quarterly;
            d.Period = 5;
            d.Year = 2021;
            d.ObligatedVatNumber = null;
            d.DelegateVatNumber = "1";
            d.ContentCode = 1;
            d.SpecialCaseCode = 1;
            d.ReferenceNumber = 0;
        });

        var fields = IntrastatDeclarationValidator.Check(declaration, []).Select(i => i.Field).ToList();

        Assert.Equal(
            ["obligated_vat_number", "delegate_vat_number", "year", "periodicity", "period", "content_code", "special_case_code", "reference_number", "lines"],
            fields);
    }

    /// <summary>A sales list without statistical data keeps the statistical columns empty; with them they are required.</summary>
    [Fact]
    public void Check_AppliesTheStatisticalRules()
    {
        var goods = Goods();
        goods.NetMassKg = 1;
        var without = IntrastatDeclarationValidator.Check(Declaration(), [goods]);
        var with = IntrastatDeclarationValidator.Check(Declaration(d => (d.IncludesStatisticalData, d.HasAnnualFlowsAbove20Million) = (true, true)), [Goods()]);

        Assert.Equal(["lines.0.net_mass_kg"], without.Select(i => i.Field));
        Assert.Equal(
            ["lines.0.transaction_nature_b", "lines.0.net_mass_kg", "lines.0.statistical_value_eur", "lines.0.delivery_terms", "lines.0.transport_mode", "lines.0.goods_country_code", "lines.0.origin_country_code", "lines.0.province_code"],
            with.Select(i => i.Field));
    }

    /// <summary>A triangular operation carries the fiscal data only, and services exclude Northern Ireland and goods columns.</summary>
    [Fact]
    public void Check_ChecksTriangularOperationsAndServices()
    {
        var triangular = Goods();
        triangular.TransactionNatureA = "A";
        var service = Service();
        service.PartnerCountryCode = "XI";
        service.Cn8Code = "84713000";

        var fields = IntrastatDeclarationValidator.Check(Declaration(), [triangular, service]).Select(i => i.Field).ToList();

        Assert.Equal(["lines.1.partner_country_code", "lines.1.cn8_code"], fields);
    }

    /// <summary>The issues become a validation failure keyed by field.</summary>
    [Fact]
    public void ToException_GroupsTheIssuesByField()
    {
        var exception = IntrastatDeclarationValidator.ToException([new IntrastatIssue("lines", "a"), new IntrastatIssue("lines", "b")]);

        Assert.Equal(["a", "b"], exception.Errors["lines"]);
        Assert.Throws<ArgumentNullException>(() => IntrastatDeclarationValidator.ToException(null!));
        Assert.Throws<ArgumentNullException>(() => IntrastatDeclarationValidator.Check(null!, []));
        Assert.Throws<ArgumentNullException>(() => IntrastatDeclarationValidator.Check(Declaration(), null!));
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
        Cn8Code = "84713000",
    };

    private static IntrastatDeclarationLine Service() => new()
    {
        Section = IntrastatSections.Services,
        LineNumber = 1,
        PartnerCountryCode = "DE",
        PartnerVatNumber = "123456789",
        AmountEur = 10,
        ServiceCode = "620100",
        PaymentCountryCode = "CH",
    };
}
