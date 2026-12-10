// <copyright file="PlaygroundTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Application.AiGovernance.Options;
using FatturaFacile.Application.AiGovernance.Playground;
using FatturaFacile.Application.AiGovernance.Policy;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiGovernance;

public sealed class PlaygroundTests
{
    private readonly AiGovernanceHarness _h = new();

    private TestRedactionQueryHandler Handler => new(_h.Provider, _h.Names, _h.Router, _h.UnitOfWork.Object);

    [Fact]
    public async Task Options_ListTheValuesOfTheEnumerationsAndTheProviders()
    {
        var handler = new GetOptionsQueryHandler();

        var options = await handler.Handle(new GetOptionsQuery(), default);

        Assert.Equal(DataSensitivityClasses.All, options.SensitivityClasses);
        Assert.Equal(FeatureCodes.Features, options.Features);
        Assert.Contains("all", options.BudgetFeatures);
        Assert.DoesNotContain("all", options.Features);
        Assert.Equal(ActionCategories.All, options.ActionCategories);
        Assert.Equal(RedactionModes.All, options.RedactionModes);
        Assert.Equal(["CH", "EU", "US"], options.Regions);
        Assert.Equal(13, options.PiiEntityTypes.Count);
        Assert.Equal(6, options.Providers.Count);
        Assert.Equal(new ProviderOptionDto("ollama", true, "CH"), options.Providers[0]);
        Assert.Equal(new ProviderOptionDto("openai_zdr", false, "US"), options.Providers[^1]);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Names_AreReadFromTheDataOfTheCompanyOnly()
    {
        var customer = _h.AddCustomer("Rossi", "Mario");
        var company = new Contact(ContactTypes.Customer, "CH");
        company.SetLegalProfile(null, " Acme SA ", null, null);
        var tiny = new Contact(ContactTypes.Customer, "CH");
        tiny.SetLegalProfile(null, "AB", "Only", null);
        _h.Contacts.Items.Add(company);
        _h.Contacts.Items.Add(tiny);
        var person = new ContactPerson(customer, "Bianchi");
        person.SetIdentity("Anna", "Bianchi", null);
        var noFirst = new ContactPerson(customer, "Verdi");
        _h.ContactPersons.Items.Add(person);
        _h.ContactPersons.Items.Add(noFirst);
        _ = _h.AddSupplier("Vendor Srl");
        _h.Memberships.Items.Add(new TenantMembership(_h.TenantId, _h.UserId));
        _h.Memberships.Items.Add(new TenantMembership(_h.TenantId, Guid.NewGuid()));
        _h.Memberships.Items.Add(new TenantMembership(Guid.NewGuid(), Guid.NewGuid()));

        var names = await _h.Names.ForTenantAsync(default);

        Assert.Equal(["Mario Rossi", "Rossi Mario", "Anna Bianchi", "Bianchi Anna", "Olivia Owner"], names.Persons);
        Assert.Equal(["Acme SA", "Vendor Srl"], names.Organizations);
    }

    [Fact]
    public async Task TestRedaction_ShowsThePlaceholdersTheCountsAndTheRoute()
    {
        var result = await Handler.Handle(Query("Pay CH9300762011623852957 to Sig. Mario Rossi, again CH9300762011623852957"), default);

        Assert.Equal("Pay CH9300762011623852957 to Sig. Mario Rossi, again CH9300762011623852957", result.Original);
        Assert.Equal("Pay [IBAN_1] to Sig. [PER_1], again [IBAN_1]", result.Redacted);
        Assert.Equal("strict", result.RedactionMode);
        Assert.Equal(3, result.EntityCount);
        Assert.Equal(2, result.Counts["IBAN"]);
        Assert.Equal([new RedactedEntityDto("[IBAN_1]", "IBAN", 2), new RedactedEntityDto("[PER_1]", "PER", 1)], result.Entities);
        Assert.True(result.Routing.Allowed);
        Assert.Equal("ollama", result.Routing.Route!.Provider);
        Assert.False(result.RequiresHitl);
        Assert.Equal("none", result.ActionCategory);
        Assert.Equal(1, _h.Saves);
        Assert.Equal(6, _h.Routing.Added.Count);
    }

    [Fact]
    public async Task TestRedaction_UsesTheNamesOfTheCompanyAndTheRulesOfThePolicy()
    {
        _ = _h.AddCustomer("Rossi", "Mario");
        var policy = await _h.Provider.ForTenantAsync(default);
        using var rules = JsonDocument.Parse("""{"EMAIL":{"enabled":false},"IBAN":{"enabled":true,"patterns":["/AB\\d{6}/i"]}}""");
        policy.PiiEntityRulesJson = PolicyRules.Normalise(rules.RootElement.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.Clone(), StringComparer.Ordinal));

        var result = await Handler.Handle(Query("Mario Rossi wrote from a@b.ch about ab123456"), default);

        Assert.Equal("[PER_1] wrote from a@b.ch about [IBAN_1]", result.Redacted);
    }

    [Fact]
    public async Task TestRedaction_ShowsTheStrictViewWhenTheModeIsAuditOnlyAndTheModeThatWasAskedFor()
    {
        var audit = await Handler.Handle(Query("mail a@b.ch Via Roma 1", mode: RedactionModes.AuditOnly), default);
        var balanced = await Handler.Handle(Query("mail a@b.ch Via Roma 1", mode: RedactionModes.Balanced), default);

        Assert.Equal("mail [EMAIL_1] [ADDR_1]", audit.Redacted);
        Assert.Equal("audit_only", audit.RedactionMode);
        Assert.Equal("mail [EMAIL_1] Via Roma 1", balanced.Redacted);
        Assert.Equal("balanced", balanced.RedactionMode);
    }

    [Fact]
    public async Task TestRedaction_AppliesTheActionCategoryTheReviewRuleAndTheSensitivityOfHrData()
    {
        _h.EverHadRoutingRules = true;
        _ = _h.AddRule(r => r.DataSensitivityClass = DataSensitivityClasses.RestrictedHrHealthLegal);

        var hr = await Handler.Handle(Query("x", DataSensitivityClasses.Internal, FeatureCodes.Copilot, category: ActionCategories.Hr), default);
        var accounting = await Handler.Handle(Query("x", feature: FeatureCodes.AccountingAssistant), default);
        var plain = await Handler.Handle(Query("x", DataSensitivityClasses.Public), default);

        Assert.True(hr.RequiresHitl);
        Assert.Equal("hr", hr.ActionCategory);
        Assert.True(hr.Routing.Allowed);
        Assert.Equal("accounting", accounting.ActionCategory);
        Assert.True(accounting.RequiresHitl);
        Assert.False(accounting.Routing.Allowed);
        Assert.Equal("no_sovereign_route", accounting.Routing.Reason);
        Assert.False(plain.RequiresHitl);
        Assert.False(plain.Routing.Allowed);
        Assert.Empty(plain.Entities);
        Assert.Equal(0, plain.EntityCount);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler.Handle(null!, default));
    }

    [Fact]
    public async Task Validator_RequiresTheTextAndTheChoicesToBeKnown()
    {
        var validator = new TestRedactionQueryValidator();

        Assert.True((await validator.ValidateAsync(Query("text"))).IsValid);
        Assert.True((await validator.ValidateAsync(Query(new string('x', TestRedactionQueryValidator.TextMaxLength), "public", "ocr", "strict", "tax"))).IsValid);
        var missing = await validator.ValidateAsync(new TestRedactionQuery(null, null, null, null, null));
        Assert.Equal("Text", Assert.Single(missing.Errors).PropertyName);
        var wrong = await validator.ValidateAsync(Query(new string('x', TestRedactionQueryValidator.TextMaxLength + 1), "secret", "all", "loud", "magic"));
        Assert.Equal(["Text", "action_category", "data_sensitivity_class", "feature_code", "redaction_mode"], Fields(wrong));
    }

    [Fact]
    public void Defaults_MapTheFeaturesToTheirActionCategory()
    {
        Assert.Equal("accounting", AiGovernanceDefaults.ActionCategoryOf(FeatureCodes.AccountingAssistant));
        Assert.Equal("none", AiGovernanceDefaults.ActionCategoryOf(FeatureCodes.Copilot));
    }

    private static TestRedactionQuery Query(string text, string? dataClass = null, string? feature = null, string? mode = null, string? category = null) =>
        new(text, dataClass, feature, mode, category);

    private static string[] Fields(FluentValidation.Results.ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
