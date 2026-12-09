// <copyright file="AiCognitiveHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Executors;
using FatturaFacile.Application.AiCognitive.Settings;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The AI cognitive layer over in-memory stores, on Monday 15 June 2026 at 09:00 UTC.
/// </summary>
public sealed class AiCognitiveHarness
{
    public AiCognitiveHarness()
    {
        Clock.SetupGet(c => c.UtcNow).Returns(Now);
        Tenant.SetupGet(t => t.TenantId).Returns(TenantId);
        User.SetupGet(u => u.UserId).Returns(UserId);
        UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Callback(() => Saves++).ReturnsAsync(1);
        UnitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Callback(() => Transactions++).ReturnsAsync(Transaction.Object);
        Protector.Setup(p => p.Protect(It.IsAny<string>())).Returns<string>(text => "enc:" + text);
        Protector.Setup(p => p.Unprotect(It.IsAny<string>())).Returns<string>(text =>
            text.StartsWith("enc:", StringComparison.Ordinal) ? text[4..] : throw new CryptographicException("Not protected by this key."));
        Vault = new AiCredentialVault(Protector.Object);
        Policy = new AutomationPolicy(Rules);
        Auditor = new AiAuditor(Trails, Query, Tenant.Object, Clock.Object);
        Matcher = new ContactMatcher(Contacts, Query);
        Normalizer = new ExtractionNormalizer(Matcher);
        Executors = [Acknowledge];
        Service = new SuggestionService(Suggestions, Executors, Policy, Auditor, Query, UnitOfWork.Object, Clock.Object);
        Pipeline = new CognitivePipelineService(Gateway, Policy, Normalizer, Service);
        Consent = new TenantAiConsent(Settings);
    }

    public static DateTime Now { get; } = new(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc);

    public Guid TenantId { get; } = Guid.CreateVersion7();

    public Guid UserId { get; } = Guid.CreateVersion7();

    public int Saves { get; private set; }

    public int Transactions { get; private set; }

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<ITenantProvider> Tenant { get; } = new();

    public Mock<ICurrentUserService> User { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<IUnitOfWorkTransaction> Transaction { get; } = new();

    public Mock<ISecretProtector> Protector { get; } = new();

    public FakeQueryExecutor Query { get; } = new();

    public FakeAiProviderGateway Gateway { get; } = new();

    public InMemoryRepository<AiProviderConfig> Providers { get; } = new();

    public InMemoryRepository<AiAutomationRule> Rules { get; } = new();

    public InMemoryRepository<CognitiveSuggestion> Suggestions { get; } = new();

    public InMemoryRepository<AiAuditTrail> Trails { get; } = new();

    public InMemoryRepository<AiUsageLog> Usage { get; } = new();

    public InMemoryRepository<TenantAiSetting> Settings { get; } = new();

    public InMemoryRepository<Contact> Contacts { get; } = new();

    public InMemoryRepository<BankStatementLine> Lines { get; } = new();

    public InMemoryRepository<Invoice> Invoices { get; } = new();

    public AcknowledgeSuggestionExecutor Acknowledge { get; } = new();

    public IList<ISuggestionExecutor> Executors { get; }

    public AiCredentialVault Vault { get; }

    public AutomationPolicy Policy { get; }

    public AiAuditor Auditor { get; }

    public ContactMatcher Matcher { get; }

    public ExtractionNormalizer Normalizer { get; }

    public SuggestionService Service { get; }

    public CognitivePipelineService Pipeline { get; }

    public TenantAiConsent Consent { get; }

    public AiProviderPresenter Presenter => new(TestMapper.Create(), Vault);

    public CognitiveSuggestion AddSuggestion(string kind = SuggestionKinds.Contact, string payload = /*lang=json,strict*/ "{\"company_name\":\"Rossi\"}", decimal confidence = 0.9m, Action<CognitiveSuggestion>? configure = null)
    {
        var suggestion = new CognitiveSuggestion(kind, "email", payload, confidence) { Fingerprint = "f" + Suggestions.Items.Count.ToString(CultureInfo.InvariantCulture) };
        suggestion.AssignTenant(TenantId);
        suggestion.StampCreated(Now.AddMinutes(Suggestions.Items.Count), by: null);
        configure?.Invoke(suggestion);
        Suggestions.Items.Add(suggestion);
        return suggestion;
    }

    public AiAutomationRule AddRule(string workflow, Action<AiAutomationRule>? configure = null)
    {
        var rule = new AiAutomationRule(workflow);
        rule.AssignTenant(TenantId);
        configure?.Invoke(rule);
        Rules.Items.Add(rule);
        return rule;
    }

    public AiProviderConfig AddProvider(string provider, Action<AiProviderConfig>? configure = null)
    {
        var config = new AiProviderConfig(provider);
        config.AssignTenant(TenantId);
        configure?.Invoke(config);
        Providers.Items.Add(config);
        return config;
    }

    public Contact AddContact(string? email = null, string? vat = null, string? company = null)
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.AssignTenant(TenantId);
        Contacts.Items.Add(contact);
        contact.SetLegalProfile(company is null ? LegalTypes.Person : LegalTypes.Company, company, company is null ? "Mario" : null, company is null ? "Rossi" : null);
        contact.SetChannels(email, phone: null);
        contact.SetFiscalIdentifiers(vat, fiscalCode: null, uidNumber: null, eoriNumber: null);

        return contact;
    }
}
