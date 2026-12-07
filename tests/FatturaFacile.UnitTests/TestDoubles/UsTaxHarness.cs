// <copyright file="UsTaxHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services of the US sales tax data: a ledger harness, in-memory jurisdictions, rates, nexuses,
/// certificates and contacts, and the rate resolver, the calculation service and the preload service.
/// </summary>
public sealed class UsTaxHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UsTaxHarness"/> class.
    /// </summary>
    public UsTaxHarness()
    {
        Resolver = new UsSalesTaxRateResolver(Jurisdictions, Rates);
        Calculator = new UsSalesTaxCalculationService(Resolver, Certificates, Nexuses);
        Preloader = new UsSalesTaxPreloadService(Jurisdictions, Rates);
    }

    /// <summary>
    /// Gets the general ledger harness.
    /// </summary>
    public LedgerHarness Ledger { get; } = new();

    /// <summary>
    /// Gets the accounting access check.
    /// </summary>
    public LedgerAccountingAccess Access => Ledger.Access;

    /// <summary>
    /// Gets the jurisdictions.
    /// </summary>
    public InMemoryRepository<UsTaxJurisdiction> Jurisdictions { get; } = new();

    /// <summary>
    /// Gets the rates.
    /// </summary>
    public InMemoryRepository<UsTaxRate> Rates { get; } = new();

    /// <summary>
    /// Gets the nexuses.
    /// </summary>
    public InMemoryRepository<UsTaxNexus> Nexuses { get; } = new();

    /// <summary>
    /// Gets the exemption certificates.
    /// </summary>
    public InMemoryRepository<UsTaxExemptionCertificate> Certificates { get; } = new();

    /// <summary>
    /// Gets the contacts.
    /// </summary>
    public InMemoryRepository<Contact> Contacts { get; } = new();

    /// <summary>
    /// Gets the rate resolver.
    /// </summary>
    public UsSalesTaxRateResolver Resolver { get; }

    /// <summary>
    /// Gets the calculation service.
    /// </summary>
    public UsSalesTaxCalculationService Calculator { get; }

    /// <summary>
    /// Gets the preload service.
    /// </summary>
    public UsSalesTaxPreloadService Preloader { get; }

    /// <summary>
    /// Gives the signed-in member an accounting role.
    /// </summary>
    public void GrantAccounting() => _ = Ledger.AddMembership(TenantRoles.Accountant);

    /// <summary>
    /// Gives the signed-in member a role without accounting access.
    /// </summary>
    public void GrantReadOnly() => _ = Ledger.AddMembership(TenantRoles.AccountantReadonly);

    /// <summary>
    /// Adds a jurisdiction.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="state">The state.</param>
    /// <param name="level">The level.</param>
    /// <param name="county">The county.</param>
    /// <param name="city">The city.</param>
    /// <param name="zipPrefix">The ZIP prefix.</param>
    /// <param name="active">Whether the jurisdiction is active.</param>
    /// <returns>The jurisdiction.</returns>
    public UsTaxJurisdiction AddJurisdiction(string code = "US-CA", string state = "CA", string level = UsTaxVocabulary.LevelState, string? county = null, string? city = null, string? zipPrefix = null, bool active = true)
    {
        var jurisdiction = new UsTaxJurisdiction(code, "Name " + code, state, level, county, city, zipPrefix);
        if (!active)
        {
            jurisdiction.Revise(code, jurisdiction.Name, county, city, zipPrefix, isActive: false);
        }

        Jurisdictions.Items.Add(jurisdiction);
        return jurisdiction;
    }

    /// <summary>
    /// Adds a rate.
    /// </summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="percent">The rate in percent.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="shipping">Whether the rate applies to the shipping.</param>
    /// <returns>The rate.</returns>
    public UsTaxRate AddRate(UsTaxJurisdiction jurisdiction, decimal percent = 7.25m, string from = "2025-01-01", string? to = null, bool shipping = false)
    {
        ArgumentNullException.ThrowIfNull(jurisdiction);
        var rate = new UsTaxRate(jurisdiction.Id, percent, DateOnly.Parse(from, System.Globalization.CultureInfo.InvariantCulture), to is null ? null : DateOnly.Parse(to, System.Globalization.CultureInfo.InvariantCulture), shipping);
        Rates.Items.Add(rate);
        return rate;
    }

    /// <summary>
    /// Adds a nexus.
    /// </summary>
    /// <param name="state">The state.</param>
    /// <param name="established">The first day.</param>
    /// <param name="ended">The last day.</param>
    /// <returns>The nexus.</returns>
    public UsTaxNexus AddNexus(string state = "CA", string established = "2025-01-01", string? ended = null)
    {
        var nexus = new UsTaxNexus(state, "physical", DateOnly.Parse(established, System.Globalization.CultureInfo.InvariantCulture));
        nexus.Revise("physical", nexus.EstablishedOn, ended is null ? null : DateOnly.Parse(ended, System.Globalization.CultureInfo.InvariantCulture), registrationNumber: null, salesThreshold: null, transactionsThreshold: null);
        Nexuses.Items.Add(nexus);
        return nexus;
    }

    /// <summary>
    /// Adds an exemption certificate.
    /// </summary>
    /// <param name="contactId">The customer.</param>
    /// <param name="state">The state.</param>
    /// <param name="issued">The issue day.</param>
    /// <param name="expires">The expiry day.</param>
    /// <param name="jurisdictionId">The jurisdiction the certificate is limited to.</param>
    /// <param name="active">Whether the certificate is active.</param>
    /// <returns>The certificate.</returns>
    public UsTaxExemptionCertificate AddCertificate(Guid contactId, string state = "CA", string issued = "2025-01-01", string? expires = null, Guid? jurisdictionId = null, bool active = true)
    {
        var certificate = new UsTaxExemptionCertificate(contactId, state, "CERT-1", DateOnly.Parse(issued, System.Globalization.CultureInfo.InvariantCulture));
        certificate.Revise(jurisdictionId, "CERT-1", UsTaxVocabulary.ReasonResale, certificate.IssuedOn, expires is null ? null : DateOnly.Parse(expires, System.Globalization.CultureInfo.InvariantCulture), active, notes: null);
        Certificates.Items.Add(certificate);
        return certificate;
    }

    /// <summary>
    /// Adds a contact.
    /// </summary>
    /// <returns>The contact.</returns>
    public Contact AddContact()
    {
        var contact = new Contact("customer", "US");
        Contacts.Items.Add(contact);
        return contact;
    }
}
