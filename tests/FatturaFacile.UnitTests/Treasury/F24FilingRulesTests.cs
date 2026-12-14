// <copyright file="F24FilingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.F24;
using FatturaFacile.Application.Treasury.SddMandates;
using FatturaFacile.Domain.Treasury;
using FluentValidation.Results;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Treasury;

/// <summary>The pure rules of the F24 filing and of the SDD mandates.</summary>
public sealed class F24FilingRulesTests
{
    private static readonly DateTime Built = new(2026, 3, 2, 10, 20, 30, DateTimeKind.Utc);

    [Fact]
    public void Entratel_WritesFixedLengthRecordsWithTotals()
    {
        var delegation = Delegation();
        delegation.HasComplianceVisto = true;
        F24DelegationLine[] lines =
        [
            Line(F24Sections.Imu, "3918", 10m, position: 1),
            Line(F24Sections.Erario, "1040", 100.5m, position: 2),
            Line(F24Sections.Inps, "DM10", 0m, credit: 0.5m, position: 3),
            Line(F24Sections.Regioni, "3802", 1m, position: 4),
            Line(F24Sections.Inail, "P", 1m, position: 5),
        ];
        lines[0].ImuFlags = /*lang=json,strict*/ "{\"ravvedimento\":true,\"advance\":true,\"properties_count\":2,\"deduction\":12.5}";
        lines[1].LineKind = F24LineKinds.RavvedimentoInterest;
        lines[3].LineKind = F24LineKinds.RavvedimentoPenalty;
        lines[4].LineKind = F24LineKinds.Compensation;

        var records = F24EntratelFileBuilder.Build(delegation, lines, "IT60 X054 2811 1010 0000 0123 456", new F24EntratelSupplier("12345678901", Built))
            .Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(8, records.Length);
        Assert.All(records, r => Assert.Equal(F24EntratelFileBuilder.RecordLength - 2, r.Length));
        Assert.StartsWith("AFATTFACILE12345678901     202603021020300100", records[0], StringComparison.Ordinal);
        var form = records[1];
        Assert.Equal("MULLER D'ASSA SS", form.Substring(17, 16));
        Assert.Equal(("IT60X0542811101000000123456", "X", "05428", "11101"), (form.Substring(166, 27), form.Substring(193, 1), form.Substring(194, 5), form.Substring(199, 5)));
        Assert.Equal(("000000000011250", "000000000000050", "000000000011200", "0005", "N", "S"), (form.Substring(216, 15), form.Substring(231, 15), form.Substring(246, 15), form.Substring(261, 4), form.Substring(265, 1), form.Substring(266, 1)));
        Assert.Equal(["E", "P", "R", "L", "N"], records.Skip(2).Take(5).Select(r => r.Substring(5, 1)));
        Assert.Equal(["I", "T", "P", "T", "C"], records.Skip(2).Take(5).Select(r => r.Substring(91, 1)));
        Assert.Equal(("S", " ", "S", " ", "002", "000000001250"), (records[5].Substring(92, 1), records[5].Substring(93, 1), records[5].Substring(94, 1), records[5].Substring(95, 1), records[5].Substring(96, 3), records[5].Substring(99, 12)));
        Assert.Equal("Z000001000005000000000011250000000000000050000000000011200000008", records[7].TrimEnd());
    }

    [Fact]
    public void Entratel_LeavesTheAccountBlankAndFlagsAZeroBalance()
    {
        F24DelegationLine[] lines = [Line(F24Sections.Erario, "1040", 1m), Line(F24Sections.Erario, "6001", 0m, credit: 1m)];

        var form = F24EntratelFileBuilder.Build(Delegation(), lines, payerIban: null, new F24EntratelSupplier(FiscalCode: null, Built)).Split("\r\n")[1];

        Assert.Equal(new string(' ', 27 + 1 + 5 + 5 + 12), form.Substring(166, 50));
        Assert.Equal("S", form.Substring(265, 1));
    }

    [Theory]
    [InlineData(F24Sections.Erario, "6001", F24LineKinds.Tax, "f24_vat_payable_account_code")]
    [InlineData(F24Sections.Erario, "1040", F24LineKinds.Tax, "f24_withholding_payable_account_code")]
    [InlineData(F24Sections.Erario, "2003", F24LineKinds.Tax, "f24_income_tax_payable_account_code")]
    [InlineData(F24Sections.Regioni, "3802", F24LineKinds.Tax, "f24_income_tax_payable_account_code")]
    [InlineData(F24Sections.Inps, "DM10", F24LineKinds.Tax, "f24_social_security_payable_account_code")]
    [InlineData(F24Sections.Inail, "P", F24LineKinds.Tax, "f24_social_security_payable_account_code")]
    [InlineData(F24Sections.Imu, "3918", F24LineKinds.Tax, "f24_local_tax_payable_account_code")]
    [InlineData(F24Sections.Erario, "1989", F24LineKinds.RavvedimentoInterest, "f24_interest_expense_account_code")]
    [InlineData(F24Sections.Erario, "8904", F24LineKinds.RavvedimentoPenalty, "f24_penalty_expense_account_code")]
    public void SettingOf_PicksTheAccountOfTheTaxFamily(string section, string code, string kind, string expected)
    {
        var line = Line(section, code, 1m);
        line.LineKind = kind;

        Assert.Equal(expected, F24AccountFamilies.SettingOf(line));
    }

    [Fact]
    public void Mandate_ComputesTheSequenceTypeAndTheExpiry()
    {
        var mandate = new SddMandate { SignatureDate = new DateOnly(2022, 1, 1) };
        Assert.Equal(SddSequenceTypes.First, mandate.NextSequenceType);
        mandate.FirstSubmittedAt = Built;
        Assert.Equal(SddSequenceTypes.Recurrent, mandate.NextSequenceType);
        mandate.IsFinal = true;
        Assert.Equal(SddSequenceTypes.Final, mandate.NextSequenceType);
        mandate.SequenceMode = SddSequenceModes.OneOff;
        Assert.Equal(SddSequenceTypes.OneOff, mandate.NextSequenceType);

        Assert.Null(mandate.ExpiryReason(new DateOnly(2025, 1, 1)));
        Assert.Equal("unused_36_months", mandate.ExpiryReason(new DateOnly(2025, 1, 2)));
        mandate.LastCollectionDate = new DateOnly(2025, 1, 1);
        Assert.Null(mandate.ExpiryReason(new DateOnly(2026, 1, 1)));
        mandate.ValidUntil = new DateOnly(2025, 12, 31);
        Assert.Equal("valid_until", mandate.ExpiryReason(new DateOnly(2026, 1, 1)));
    }

    [Fact]
    public void Amendment_KeepsThePreviousValuesAndReportsOnlyTheChanges()
    {
        var mandate = new SddMandate { MandateReference = "A1", DebtorIban = "IT60X0542811101000000123456", DebtorName = "Old" };

        var same = SddMandateAmendment.Apply(mandate, new AmendSddMandateCommand { MandateReference = new(" a1 "), DebtorName = new("Old"), DebtorIban = new("IT60 X054 2811 1010 0000 0123 456"), NoticeDays = new(14) });
        var changed = SddMandateAmendment.Apply(mandate, new AmendSddMandateCommand { MandateReference = new("b2"), DebtorName = new("New"), DebtorIban = new("CH9300762011623852957"), DebtorBic = new("poFichbexxx"), NoticeDays = new(5) });

        Assert.Empty(same);
        Assert.Equal(["debtor_bic", "debtor_iban", "debtor_name", "mandate_reference", "notice_days", "previous_debtor_iban", "previous_mandate_reference"], changed.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(("B2", "A1", "IT60X0542811101000000123456", "POFICHBEXXX"), (mandate.MandateReference, mandate.PreviousMandateReference, mandate.PreviousDebtorIban, mandate.DebtorBic));
    }

    [Fact]
    public void Uploads_AreCheckedAndTheNameIsSanitised()
    {
        var failures = new List<ValidationFailure>();

        TreasuryUploadRules.Check(failures, "receipt", new TreasuryUpload("a.pdf", new byte[1]), "pdf", "xml");
        Assert.Empty(failures);
        TreasuryUploadRules.Check(failures, "receipt", new TreasuryUpload("a.exe", ReadOnlyMemory<byte>.Empty), "pdf");
        TreasuryUploadRules.Check(failures, "receipt", new TreasuryUpload("a.pdf", new byte[(TreasuryUploadRules.MaxKilobytes * 1024) + 1]), "pdf");

        Assert.Equal(3, failures.Count);
        Assert.Equal("evil_.pdf", TreasuryUploadRules.SafeName("..\\..//evil?.pdf"));
        Assert.Equal(100, TreasuryUploadRules.SafeName(new string('n', 200) + ".pdf").Length);
    }

    [Fact]
    public void Mapping_PresentsTheMandateAndItsLog()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<SddMandateMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

        var mandate = mapper.Map<SddMandateDto>(new SddMandate { DocumentPath = "x", SequenceMode = SddSequenceModes.OneOff });
        var entry = mapper.Map<SddMandateEventDto>(new SddMandateEvent { Payload = /*lang=json,strict*/ "{\"reason\":\"r\"}" });
        var empty = mapper.Map<SddMandateEventDto>(new SddMandateEvent());

        Assert.Equal((true, "OOFF"), (mandate.HasDocument, mandate.NextSequenceType));
        Assert.Null(mandate.Events);
        Assert.Equal("r", entry.Payload!.Value.GetProperty("reason").GetString());
        Assert.Null(empty.Payload);
    }

    private static F24Delegation Delegation() => new()
    {
        TaxpayerFiscalCode = "RSSMRA80A01H501U",
        TaxpayerName = "Müller d'Assà ß",
        TaxpayerBirthDate = new DateOnly(1980, 1, 2),
        PaymentDate = DateOnly.Parse("2026-03-16", CultureInfo.InvariantCulture),
    };

    private static F24DelegationLine Line(string section, string code, decimal debit, decimal credit = 0m, int position = 0) =>
        new() { Section = section, TaxCode = code, DebitAmount = debit, CreditAmount = credit, Position = position };
}
