// <copyright file="AgentCommissionsHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AgentCommissions.Agents;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.Rules;
using FatturaFacile.Application.AgentCommissions.Zones;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The agent commissions over in-memory stores, on Monday 15 June 2026 at 09:00 UTC.
/// </summary>
public sealed class AgentCommissionsHarness
{
    public AgentCommissionsHarness()
    {
        Clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc));
        UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Callback(() => Saves++).ReturnsAsync(1);
        References = new AgentCommissionReferences(Representatives, Profiles, Categories, Contacts, Zones);
        Reader = new AgentReader(Profiles, Representatives);
        ParentGuard = new AgentParentGuard(Profiles);
        RuleReads = new RuleReader(Rules, Tiers, Zones);
        TierWriter = new RuleTierWriter(Tiers);
        Catalogue = new ZoneCatalogue(Zones);
        ZoneMatcher = new ZoneResolver(Contacts, Addresses, Zones);
        RuleMatcher = new RuleResolver(Rules);
    }

    public static DateOnly Today { get; } = new(2026, 6, 15);

    public Guid TenantId { get; } = Guid.CreateVersion7();

    public int Saves { get; private set; }

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public InMemoryRepository<SalesRepresentative> Representatives { get; } = new();

    public InMemoryRepository<AgentProfile> Profiles { get; } = new();

    public InMemoryRepository<CommissionRule> Rules { get; } = new();

    public InMemoryRepository<CommissionRuleTier> Tiers { get; } = new();

    public InMemoryRepository<CommissionZone> Zones { get; } = new();

    public InMemoryRepository<ProductCategory> Categories { get; } = new();

    public InMemoryRepository<Contact> Contacts { get; } = new();

    public InMemoryRepository<ContactAddress> Addresses { get; } = new();

    public AgentCommissionReferences References { get; }

    public AgentReader Reader { get; }

    public AgentParentGuard ParentGuard { get; }

    public RuleReader RuleReads { get; }

    public RuleTierWriter TierWriter { get; }

    public ZoneCatalogue Catalogue { get; }

    public ZoneResolver ZoneMatcher { get; }

    public RuleResolver RuleMatcher { get; }

    public SalesRepresentative AddRepresentative(string name, decimal rate = 7.5m)
    {
        var representative = new SalesRepresentative("R-" + name, name, rate);
        representative.AssignTenant(TenantId);
        representative.SetContact(name.ToLowerInvariant() + "@agents.test", null, null);
        Representatives.Items.Add(representative);
        return representative;
    }

    public AgentProfile AddAgent(SalesRepresentative representative, string type = AgentTypes.Direct, Action<AgentProfile>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(representative);
        var profile = new AgentProfile(representative.Id, type, FiscalRegimes.Enasarco);
        profile.AssignTenant(TenantId);
        profile.StampCreated(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMinutes(Profiles.Items.Count), by: null);
        configure?.Invoke(profile);
        Profiles.Items.Add(profile);
        return profile;
    }

    public CommissionZone AddZone(string code, string? country = null, string[]? regions = null, bool active = true)
    {
        var zone = new CommissionZone(code, "Zone " + code) { Country = country, Regions = regions, IsActive = active };
        zone.AssignTenant(TenantId);
        Zones.Items.Add(zone);
        return zone;
    }

    public CommissionRule AddRule(string name, Action<CommissionRule>? configure = null, params CommissionTierBand[] bands)
    {
        var rule = new CommissionRule(name, RateTypes.Percentage) { Rate = 5m };
        rule.AssignTenant(TenantId);
        configure?.Invoke(rule);
        Rules.Items.Add(rule);
        foreach (var band in bands)
        {
            var tier = new CommissionRuleTier(rule.Id, band.From, band.To, band.Rate);
            tier.AssignTenant(TenantId);
            Tiers.Items.Add(tier);
        }

        return rule;
    }

    public Contact AddContact(string country = "CH")
    {
        var contact = new Contact(ContactTypes.Customer, country);
        contact.AssignTenant(TenantId);
        Contacts.Items.Add(contact);
        return contact;
    }

    public ContactAddress AddAddress(Contact contact, string? state, string country = "CH", bool isDefault = false, string type = ContactAddressTypes.Billing)
    {
        ArgumentNullException.ThrowIfNull(contact);
        var address = new ContactAddress(contact.Id, "Via Roma", "6900", "Lugano", country);
        address.SetLocation("Via Roma", null, "6900", "Lugano", state, country);
        address.SetType(type);
        address.SetDefault(isDefault);
        address.AssignTenant(TenantId);
        Addresses.Items.Add(address);
        return address;
    }

    public ProductCategory AddCategory(string name = "Wine")
    {
        var category = new ProductCategory(name);
        category.AssignTenant(TenantId);
        Categories.Items.Add(category);
        return category;
    }
}
