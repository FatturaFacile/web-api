// <copyright file="ItalianTaxHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ItalianVat.Cu;
using FatturaFacile.Application.ItalianVat.F24;
using FatturaFacile.Application.Sales.Tax;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sales.Fiscal;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// In-memory repositories and services of the CU, F24 and Italian tax handlers.
/// </summary>
public sealed class ItalianTaxHarness
{
    /// <summary>The instant of the clock.</summary>
    public static readonly DateTime Now = new(2026, 3, 15, 10, 0, 0, DateTimeKind.Utc);

    /// <summary>Initializes a new instance of the <see cref="ItalianTaxHarness"/> class.</summary>
    public ItalianTaxHarness()
    {
        Tenant = new Tenant("Studio", "Studio Srl");
        Tenant.SetFiscalIdentifiers("12345678903", "IT12345678903", uidNumber: null);
        Tenants.Items.Add(Tenant);
        _ = TenantProvider.SetupGet(p => p.TenantId).Returns(Tenant.Id);
        _ = Clock.SetupGet(c => c.UtcNow).Returns(Now);
    }

    /// <summary>Gets the active tenant.</summary>
    public Tenant Tenant { get; }

    /// <summary>Gets the tenants.</summary>
    public InMemoryRepository<Tenant> Tenants { get; } = new();

    /// <summary>Gets the contacts.</summary>
    public InMemoryRepository<Contact> Contacts { get; } = new();

    /// <summary>Gets the certifications.</summary>
    public InMemoryRepository<ItalianVatCuCertification> Certifications { get; } = new();

    /// <summary>Gets the F24 payments.</summary>
    public InMemoryRepository<ItalianVatF24Payment> Payments { get; } = new();

    /// <summary>Gets the withholding settlements.</summary>
    public InMemoryRepository<WithholdingSettlement> Settlements { get; } = new();

    /// <summary>Gets the withholding register lines.</summary>
    public InMemoryRepository<WithholdingSettlementLine> Lines { get; } = new();

    /// <summary>Gets the sales invoices.</summary>
    public InMemoryRepository<Invoice> Invoices { get; } = new();

    /// <summary>Gets the ENASARCO annual limits.</summary>
    public InMemoryRepository<EnasarcoAnnualLimit> Limits { get; } = new();

    /// <summary>Gets the ENASARCO parameters.</summary>
    public InMemoryRepository<EnasarcoParameter> Parameters { get; } = new();

    /// <summary>Gets the supplier invoices.</summary>
    public InMemoryRepository<PassiveInvoice> PassiveInvoices { get; } = new();

    /// <summary>Gets the supplier withholdings.</summary>
    public InMemoryRepository<PassiveInvoiceWithholding> Withholdings { get; } = new();

    /// <summary>Gets the supplier payments.</summary>
    public InMemoryRepository<SupplierPayment> SupplierPayments { get; } = new();

    /// <summary>Gets the unit of work.</summary>
    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    /// <summary>Gets the tenant provider.</summary>
    public Mock<ITenantProvider> TenantProvider { get; } = new();

    /// <summary>Gets the clock.</summary>
    public Mock<IDateTimeProvider> Clock { get; } = new();

    /// <summary>Gets the certification reader.</summary>
    public ItalianVatCuReader CuReader => new(Certifications);

    /// <summary>Gets the sender reader.</summary>
    public ItalianVatCuSenderReader Senders => new(Tenants, TenantProvider.Object);

    /// <summary>Gets the F24 reader.</summary>
    public ItalianVatF24Reader F24Reader => new(Payments);

    /// <summary>Gets the ENASARCO service.</summary>
    public EnasarcoYearService Enasarco => new(Limits, Parameters, Invoices, Tenants, TenantProvider.Object);

    /// <summary>Gets the input resolver.</summary>
    public ItalianFiscalInputResolver Resolver => new(Tenants, TenantProvider.Object, Enasarco, Clock.Object);

    /// <summary>Adds a natural person with a valid tax code.</summary>
    /// <returns>The contact.</returns>
    public Contact AddPerson()
    {
        var contact = new Contact(ContactTypes.Supplier, "IT");
        contact.SetLegalProfile(legalType: null, companyName: null, "Mario", "Rossi");
        contact.SetFiscalIdentifiers("IT00000000000", "rssmra80a01h501u", uidNumber: null, eoriNumber: null);
        Contacts.Items.Add(contact);
        return contact;
    }

    /// <summary>Adds a register line.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="payment">The supplier payment.</param>
    /// <param name="type">The withholding type.</param>
    /// <param name="withheld">The amount withheld.</param>
    /// <param name="settlement">The settlement.</param>
    /// <param name="code">The F24 code.</param>
    /// <param name="reason">The reason.</param>
    public void AddLine(Guid supplier, Guid payment, string type, decimal withheld, Guid? settlement = null, string? code = "1040", string? reason = "a") =>
        Lines.Items.Add(new WithholdingSettlementLine(
            settlement ?? Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            payment,
            supplier,
            "P-1",
            new DateOnly(2025, 3, 10),
            type,
            new WithholdingLineAmounts(reason, code, 1220m, 1000m, 20m, withheld, DetailAssumed: false)));

    /// <summary>Replaces the fiscal preferences of the tenant.</summary>
    /// <param name="json">The preferences as a JSON object.</param>
    public void SetFiscalPreferences(string json) =>
        _ = Tenant.UpdatePreferences("fiscal", JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!);
}
