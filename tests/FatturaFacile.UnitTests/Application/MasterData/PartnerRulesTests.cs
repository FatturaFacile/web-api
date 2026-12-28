// <copyright file="PartnerRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.MasterData;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.MasterData;

namespace FatturaFacile.UnitTests.Application.MasterData;

/// <summary>Scoring, field choice, row grouping and validation.</summary>
public sealed class PartnerRulesTests
{
    /// <summary>The same VAT number written differently is a certain duplicate.</summary>
    [Fact]
    public void Score_SameVat()
    {
        var first = Partner("Acme SA", "CHE-123.456.789", "info@acme.ch");
        var second = Partner("Acme AG", "CHE123456789MWST", "sales@acme.ch");

        var score = DuplicateMatcher.Score(PartnerSignature.From(first), PartnerSignature.From(second));

        Assert.Equal(100, score.Percentage);
        Assert.Contains(MdmVocabulary.ExactVat, score.Reasons);
        Assert.Contains(MdmVocabulary.SamePhoneOrDomain, score.Reasons);
        Assert.Contains(MdmVocabulary.FuzzyName, score.Reasons);
    }

    /// <summary>Unrelated partners do not match.</summary>
    [Fact]
    public void Score_Unrelated()
    {
        var score = DuplicateMatcher.Score(PartnerSignature.From(Partner("Acme SA", null, null)), PartnerSignature.From(Partner("Zeta Logistics", null, null)));

        Assert.Equal(0, score.Percentage);
        Assert.Empty(score.Reasons);
    }

    /// <summary>The chosen value wins, blanks are filled and the outcome is recorded per absorbed partner.</summary>
    [Fact]
    public void Plan_ChoosesAndFills()
    {
        var survivor = Partner("Acme SA", null, "a@acme.ch");
        var absorbed = Partner("Acme Holding", "IT00743110157", "b@acme.ch");
        absorbed.SetBanking("CH9300762011623852957", qrIban: null);
        var choices = new Dictionary<string, Guid>(StringComparer.Ordinal) { ["company_name"] = absorbed.Id };

        var (values, outcomes) = FieldMerge.Plan(survivor, [absorbed], choices);
        PartnerFields.Write(survivor, values);

        Assert.Equal("Acme Holding", survivor.CompanyName);
        Assert.Equal("IT00743110157", survivor.VatNumber);
        Assert.Equal("a@acme.ch", survivor.Email);
        Assert.Equal("absorbed", outcomes[absorbed.Id]["company_name"].Winner);
        Assert.Equal("filled", outcomes[absorbed.Id]["vat_number"].Winner);
        Assert.Equal("survivor", outcomes[absorbed.Id]["email"].Winner);
        Assert.Equal("CH93****2957", outcomes[absorbed.Id]["iban"].NewValue);
    }

    /// <summary>Referencing tables are grouped as the screens count them.</summary>
    [Fact]
    public void Kinds_Total()
    {
        var partner = Guid.NewGuid();
        var counts = new[] { "invoices", "sales_orders", "customer_ledger", "contact_persons", "contact_addresses", "projects" }
            .Select(t => new PartnerReferenceCount(partner, t, "contact_id", 1))
            .ToList();

        Assert.Equal(new LinkedDocumentsDto(1, 1, 1, 1, 1, 1), PartnerReferenceKinds.Total(counts));
        Assert.Equal(1, PartnerReferenceKinds.ByColumn(counts)["invoices.contact_id"]);
    }

    /// <summary>The request validators refuse what the contract refuses.</summary>
    [Fact]
    public void Validators_Rules()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();

        Assert.True(new MergePartnersCommandValidator().Validate(new MergePartnersCommand(SurvivorPartnerId: a, AbsorbedPartnerIds: [b])).IsValid);
        Assert.True(new MergePartnersCommandValidator().Validate(new MergePartnersCommand(PartnerIds: [a, b])).IsValid);
        Assert.False(new MergePartnersCommandValidator().Validate(new MergePartnersCommand(PartnerIds: [a, a])).IsValid);
        Assert.False(new MergePartnersCommandValidator().Validate(new MergePartnersCommand(AbsorbedPartnerIds: [b])).IsValid);
        Assert.False(new PreviewMergeQueryValidator().Validate(new PreviewMergeQuery([a])).IsValid);
        Assert.False(new LookupRegistryQueryValidator().Validate(new LookupRegistryQuery("ab", "xx", "CHE", "T", 26)).IsValid);
        Assert.False(new ResolveDuplicateCandidateCommandValidator().Validate(new ResolveDuplicateCandidateCommand(a, "Merge", null, null)).IsValid);
        Assert.False(new ListDuplicateCandidatesQueryValidator().Validate(new ListDuplicateCandidatesQuery(GridRequest.Default, "x", "y", 101, null)).IsValid);
        Assert.False(new DetectDuplicatesCommandValidator().Validate(new DetectDuplicatesCommand(Country: "CHE")).IsValid);
    }

    /// <summary>The registry term is classified and the default driver warns.</summary>
    /// <param name="term">The term.</param>
    /// <param name="type">The query type.</param>
    /// <param name="scope">The registry asked.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("CHE-123.456.789", "swiss_uid", "ch")]
    [InlineData("IT00743110157", "vat", "it")]
    [InlineData("RSSMRA80A01H501U", "tax_code", "it")]
    [InlineData("Acme", "company_name", "eu")]
    public async Task Lookup_Classifies(string term, string type, string scope)
    {
        var handler = new LookupRegistryQueryHandler(new UnavailableBusinessRegistrySearch());

        var result = await handler.Handle(new LookupRegistryQuery(term, "auto", null, null, null), CancellationToken.None);

        Assert.Equal(type, result.QueryType);
        Assert.Equal(new RegistryWarningDto(scope, "unavailable"), Assert.Single(result.Warnings));
    }

    private static Contact Partner(string name, string? vat, string? email)
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(legalType: null, name, firstName: null, lastName: null);
        contact.SetFiscalIdentifiers(vat, fiscalCode: null, uidNumber: null, eoriNumber: null);
        contact.SetChannels(email, phone: null);
        return contact;
    }
}
