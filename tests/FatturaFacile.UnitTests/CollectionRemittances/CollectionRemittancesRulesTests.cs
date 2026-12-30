// <copyright file="CollectionRemittancesRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.CollectionRemittances.Eligible;
using FatturaFacile.Application.CollectionRemittances.Mandates;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.CollectionRemittances;

/// <summary>The value lists, identifiers and receivable checks of the collection remittances.</summary>
public sealed class CollectionRemittancesRulesTests
{
    private const string ItIban = "IT60X0542811101000000123456";
    private const string ChIban = "CH9300762011623852957";

    [Fact]
    public void MappingProfile_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<CollectionRemittancesMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    [Theory]
    [InlineData("IT", 5, "cbi")]
    [InlineData("li", 5, "lsv")]
    [InlineData("DE", 0, "cbi")]
    public void BatchTypes_FollowTheCountry(string country, int count, string format)
    {
        Assert.Equal(count, CollectionBatchTypes.For(country).Count);
        Assert.Equal(format, CollectionBatchTypes.ReturnFormats(country)[0]);
    }

    [Theory]
    [InlineData(69.9, "GREEN")]
    [InlineData(70, "AMBER")]
    [InlineData(90, "RED")]
    public void TrafficLight_FollowsTheUtilisation(double percentage, string light)
    {
        Assert.Equal(light, TrafficLights.ForPercentage(Math.Round((decimal)percentage, 8, MidpointRounding.ToEven)));
        Assert.Equal(light, TrafficLights.Worst([TrafficLights.Green, light]));
    }

    [Fact]
    public void CreditLine_WithoutLimit_IsUnused() => Assert.Equal(0m, new BankCreditLine { UtilizedAmount = 5m }.UtilizationPercentage);

    [Fact]
    public void ReasonCodes_MapTheBankCodes()
    {
        var cbi = ReturnReasonCatalog.All.Single(r => string.Equals(r.Source, "CBI", StringComparison.Ordinal) && string.Equals(r.Code, "01", StringComparison.Ordinal));
        Assert.Equal(("AM04", true, true), (cbi.IsoEquivalent, cbi.IsCustomerFault, cbi.IsRetryable));
        Assert.Equal(43, ReturnReasonCatalog.All.Count);
    }

    [Fact]
    public void Identifiers_AreChecked()
    {
        Assert.True(CollectionIdentifiers.IsValidSepaCreditorId("DE98ZZZ09999999999"));
        Assert.False(CollectionIdentifiers.IsValidSepaCreditorId("DE99ZZZ09999999999"));
        Assert.False(CollectionIdentifiers.IsValidSepaCreditorId("x"));
        Assert.True(CollectionIdentifiers.IsValidSwissCreditorId("NAB01"));
        Assert.True(CollectionIdentifiers.IsValidBic("BPPIITRRXXX"));
        Assert.False(CollectionIdentifiers.IsValidBic("1"));
        Assert.Equal(("05428", "11101"), CollectionIdentifiers.AbiCab(ItIban));
        Assert.Null(CollectionIdentifiers.AbiCab(ChIban));
        Assert.True(CollectionIdentifiers.HasSwissClearing(ChIban));
    }

    [Fact]
    public void B2BMandate_NeedsABusinessDebtorAndAValidBic()
    {
        var mandate = Mandate(MandateSchemes.SepaB2B, ItIban);
        Assert.Equal("collection_remittances_b2b_requires_business_debtor", Assert.Throws<FieldRuleViolationException>(() => MandateStore.Check(mandate, checkBusinessDebtor: true)).Code);
        MandateStore.Check(mandate, checkBusinessDebtor: false);
        mandate.DebtorBic = "1";
        Assert.Equal("collection_remittances_invalid_bic", Assert.Throws<FieldRuleViolationException>(() => MandateStore.Check(mandate, checkBusinessDebtor: false)).Code);
    }

    [Fact]
    public void Receivables_ReportWhatTheCustomerMisses()
    {
        var account = Guid.NewGuid();
        var riba = RemittanceLineCheck.Of(CollectionBatchTypes.CbiRiba, customer: null, account, [], new HashSet<Guid>());
        var advance = RemittanceLineCheck.Of(CollectionBatchTypes.InvoiceAdvance, customer: null, account, [], new HashSet<Guid>());
        var lsv = RemittanceLineCheck.Of(CollectionBatchTypes.LsvPlus, customer: null, account, [], new HashSet<Guid>());

        Assert.Equal(["missing_debtor_bank_coordinates", "missing_debtor_fiscal_id"], riba.Errors);
        Assert.Equal(["missing_debtor_fiscal_id"], advance.Errors);
        Assert.Equal(["missing_active_mandate", "invalid_debtor_iban", "invalid_qrr_reference"], lsv.Errors);
    }

    [Fact]
    public void DirectDebit_ChecksTheMandate()
    {
        var customer = new Contact(ContactTypes.Customer, "IT");
        var account = Guid.NewGuid();
        var mandate = Mandate(MandateSchemes.SepaB2B, ItIban);
        mandate.CustomerId = customer.Id;
        mandate.SequenceType = MandateSequenceTypes.OneOff;
        mandate.EbillDirectDebitActive = true;
        HashSet<Guid> used = [mandate.Id];

        var line = RemittanceLineCheck.Of(CollectionBatchTypes.SepaSdd, customer, account, [mandate], used);

        Assert.Equal(["mandate_not_signed", "ebill_direct_debit_active", "b2b_requires_business_debtor", "b2b_bank_mandate_not_registered", "mandate_single_use"], line.Errors);
        Assert.Equal((mandate.Id, "Debtor"), (line.Mandate!.Id, line.DebtorName));
    }

    private static DirectDebitMandate Mandate(string scheme, string iban) => new()
    {
        SchemeType = scheme,
        CreditorIdentifier = "DE98ZZZ09999999999",
        DebtorIban = iban,
        DebtorName = "Debtor",
    };
}
