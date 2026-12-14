// <copyright file="F24RulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Treasury.F24;
using FatturaFacile.Domain.Treasury;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Treasury;

/// <summary>The pure rules of the F24: validation, totals, ravvedimento, telematic file, bank coordinates, PDF content and mapping.</summary>
public sealed class F24RulesTests
{
    private const string TaxCode = "RSSMRA80A01H501U";
    private static readonly DateOnly Today = new(2026, 3, 1);

    [Fact]
    public void Check_AcceptsABalancedDelegationOfEverySection()
    {
        F24DelegationLine[] lines =
        [
            Line(F24Sections.Erario, "1040", 100m, year: "2026"),
            Line(F24Sections.Inps, "DM10", 100m, institution: "4900", number: "1234567890", period: "022026"),
            Line(F24Sections.Regioni, "3802", 10m, institution: "09", year: "2025"),
            Line(F24Sections.Imu, "3918", 10m, institution: "H501", year: "2025"),
            Line(F24Sections.Inail, "P", 10m, institution: "12345", number: "99"),
            Line(F24Sections.Erario, "6001", 0m, credit: 30m, year: "2025"),
        ];
        var delegation = Delegation();
        F24DelegationRules.ApplyTotals(delegation, lines);

        Assert.Empty(F24DelegationRules.Check(delegation, lines, Today));
        Assert.Equal((230m, 30m, 200m), (delegation.TotalDebit, delegation.TotalCredit, delegation.TotalPayable));
    }

    [Fact]
    public void Check_ReportsTheHeaderAndTheMissingLines()
    {
        var delegation = Delegation();
        delegation.TaxpayerFiscalCode = "BAD";
        delegation.TaxpayerName = " ";
        delegation.PaymentDate = Today.AddDays(-1);

        var codes = F24DelegationRules.Check(delegation, [], Today).Select(i => i.Code);

        Assert.Equal(["taxpayer_fiscal_code_invalid", "taxpayer_name_required", "payment_date_past", "no_lines"], codes);
    }

    [Fact]
    public void Check_ReportsEveryProblemOfTheLines()
    {
        F24DelegationLine[] lines =
        [
            Line("other", "1", 1m),
            Line(F24Sections.Erario, "1040", -1m),
            Line(F24Sections.Erario, "1040", 1m, credit: 1m),
            Line(F24Sections.Erario, "9999", 1m),
            Line(F24Sections.Inps, "X", 1m),
            Line(F24Sections.Regioni, "3802", 1m),
            Line(F24Sections.Imu, "3918", 1m),
            Line(F24Sections.Inail, "P", 1m),
        ];

        var problems = F24DelegationRules.Check(Delegation(), lines, Today).Select(i => i.Path + "=" + i.Code).ToList();

        Assert.Equal(
            [
                "lines.0.section=section_invalid",
                "lines.1.debit_amount=amount_invalid",
                "lines.2.debit_amount=one_side_only",
                "lines.3.tax_code=tax_code_unknown",
                "lines.3.reference_year=reference_year_required",
                "lines.4.institution_code=institution_code_invalid",
                "lines.4.reference_number=reference_number_required",
                "lines.4.reference_period=reference_period_invalid",
                "lines.5.institution_code=institution_code_invalid",
                "lines.5.reference_year=reference_year_required",
                "lines.6.institution_code=cadastral_code_invalid",
                "lines.6.reference_year=reference_year_required",
                "lines.7.institution_code=institution_code_invalid",
                "lines.7.reference_number=reference_number_required",
            ],
            problems);
    }

    [Fact]
    public void Check_RefusesNoDebitAndCreditsAboveTheDebits()
    {
        var onlyCredit = F24DelegationRules.Check(Delegation(), [Line(F24Sections.Erario, "6001", 0m, credit: 5m, year: "2025")], Today);
        var above = F24DelegationRules.Check(Delegation(), [Line(F24Sections.Erario, "1040", 1m, year: "2026"), Line(F24Sections.Erario, "6001", 0m, credit: 5m, year: "2025")], Today);

        Assert.Equal("no_debit", Assert.Single(onlyCredit).Code);
        var problem = Assert.Single(above);
        Assert.Equal(("credit_exceeds_debit", "1.00", "5.00"), (problem.Code, problem.Params["debit"], problem.Params["credit"]));
    }

    [Theory]
    [InlineData(1, "0.1")]
    [InlineData(14, "1.4")]
    [InlineData(20, "1.5")]
    [InlineData(60, "1.67")]
    [InlineData(200, "3.75")]
    [InlineData(500, "4.29")]
    [InlineData(900, "4.29")]
    public void PenaltyPercent_FollowsTheTiers(int days, string percent) =>
        Assert.Equal(decimal.Parse(percent, CultureInfo.InvariantCulture), F24RavvedimentoCalculator.PenaltyPercent(days));

    [Theory]
    [InlineData("erario", "6001", "8904", "1991")]
    [InlineData("erario", "2001", "8918", "1989")]
    [InlineData("regioni", "3802", "8901", "1989")]
    public void Ravvedimento_AddsPenaltyAndInterestWithTheCodesOfTheTax(string section, string code, string penaltyCode, string interestCode)
    {
        var lines = F24RavvedimentoCalculator.Lines(Draft(section, code, 1000m), new DateOnly(2026, 1, 16), new DateOnly(2026, 1, 26), 2.5m);

        Assert.Equal([(penaltyCode, 10m), (interestCode, 0.68m)], lines.Select(l => (l.TaxCode, l.DebitAmount)));
        Assert.Equal([F24LineKinds.RavvedimentoPenalty, F24LineKinds.RavvedimentoInterest], lines.Select(l => l.LineKind));
    }

    [Fact]
    public void Ravvedimento_SplitsTheYearsAndIsEmptyWhenNotLate()
    {
        var across = F24RavvedimentoCalculator.Lines(Draft("erario", "1040", 1000m), new DateOnly(2023, 12, 30), new DateOnly(2024, 1, 9), 2.5m);

        Assert.Equal(0.68m, across[^1].DebitAmount);
        Assert.Empty(F24RavvedimentoCalculator.Lines(Draft("erario", "1040", 1000m), Today, Today, 2.5m));
        Assert.Empty(F24RavvedimentoCalculator.Lines(Draft("erario", "1040", 0m), Today, Today.AddDays(3), 2.5m));
    }

    [Fact]
    public void TelematicFile_HasFixedRecordsInSectionOrder()
    {
        var delegation = Delegation();
        delegation.TaxpayerName = "Rossì Società & C";
        delegation.TaxpayerBirthDate = new DateOnly(1980, 1, 2);
        F24DelegationLine[] lines =
        [
            Line(F24Sections.Inail, "P", 1m),
            Line(F24Sections.Imu, "3918", 1m, position: 1),
            Line(F24Sections.Regioni, "3802", 1m, position: 2),
            Line(F24Sections.Inps, "DM10", 1m, position: 3),
            Line(F24Sections.Erario, "1040", 12.34m, position: 4),
        ];

        var content = F24TelematicFileBuilder.Build(delegation, lines, new DateTime(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc));
        var records = content.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.All(records, r => Assert.Equal(F24TelematicFileBuilder.RecordLength, r.Length));
        Assert.Equal(["HD", "TX", "ER", "IN", "RG", "IM", "IL", "TT", "EF"], records.Select(r => r[..2]));
        Assert.Contains("ROSSI SOCIETA  C", records[1], StringComparison.Ordinal);
        Assert.Contains("02011980", records[1], StringComparison.Ordinal);
        Assert.Contains("000000000001234", records[2], StringComparison.Ordinal);
        Assert.StartsWith("EF000009", records[^1], StringComparison.Ordinal);
        Assert.EndsWith("\r\n", content, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("IT60X0542811101000000123456", true, true)]
    [InlineData("IT60A0542811101000000123456", true, false)]
    [InlineData("CH9300762011623852957", false, false)]
    public void BankCoordinates_CheckTheCin(string iban, bool italian, bool valid)
    {
        Assert.Equal(italian, ItalianBankCoordinates.IsItalian(iban));
        Assert.Equal(valid, ItalianBankCoordinates.HasValidCin(iban));
    }

    [Fact]
    public void SummaryPdf_GroupsBySectionWithTotals()
    {
        var delegation = Delegation();
        F24DelegationLine[] lines = [Line(F24Sections.Erario, "1040", 10m, year: "2026"), Line(F24Sections.Erario, "6001", 0m, credit: 4m, year: "2025")];
        F24DelegationRules.ApplyTotals(delegation, lines);

        var document = F24SummaryPdfContent.Build(delegation, lines, key => key);

        Assert.Equal(3, document.Rows.Count);
        Assert.Equal(["section_total section_erario", "10.00", "4.00"], [document.Rows[2][0], document.Rows[2][5], document.Rows[2][6]]);
        Assert.Equal("total_payable: 6.00", document.Footer[2]);
        Assert.Contains("status_draft", document.Subtitle, StringComparison.Ordinal);
        Assert.Contains("status_rejected", F24SummaryPdfContent.Keys);
    }

    [Fact]
    public void Mapping_IsValid_AndReadsTheImuFlags()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<F24MappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();
        var line = Line(F24Sections.Imu, "3918", 1m);
        line.ImuFlags = /*lang=json,strict*/ "{\"Advance\":true,\"PropertiesCount\":2}";

        var dto = configuration.CreateMapper().Map<F24DelegationLineDto>(line);

        Assert.Equal((true, 2), (dto.ImuFlags!.Advance, dto.ImuFlags.PropertiesCount));
        Assert.Null(configuration.CreateMapper().Map<F24DelegationLineDto>(Line(F24Sections.Imu, "3918", 1m)).ImuFlags);
    }

    [Fact]
    public void TaxCodeCatalog_IsOrderedAndUnique()
    {
        Assert.Equal(44, F24TaxCodeCatalog.All.Count);
        Assert.Equal(F24TaxCodeCatalog.All.Count, F24TaxCodeCatalog.All.Select(c => c.TranslationKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Null(F24TaxCodeCatalog.Find(F24Sections.Inail, "P"));
    }

    private static F24Delegation Delegation() => new() { TaxpayerFiscalCode = TaxCode, TaxpayerName = "Rossi", PaymentDate = Today };

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of a line.")]
    private static F24DelegationLine Line(
        string section,
        string code,
        decimal debit,
        decimal credit = 0m,
        string? institution = null,
        string? number = null,
        string? period = null,
        string? year = null,
        int position = 0) =>
        new()
        {
            Section = section,
            TaxCode = code,
            DebitAmount = debit,
            CreditAmount = credit,
            InstitutionCode = institution,
            ReferenceNumber = number,
            ReferencePeriod = period,
            ReferenceYear = year,
            Position = position,
        };

    private static F24DraftLineDto Draft(string section, string code, decimal debit) =>
        new(section, code, null, null, null, null, null, "2026", debit, 0m, F24LineKinds.Tax, null, null, string.Empty);
}
