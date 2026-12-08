// <copyright file="SwissVatHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissVat.Returns;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The in-memory world of the Swiss VAT return services.
/// </summary>
public sealed class SwissVatHarness
{
    /// <summary>
    /// A UID-MWST with a valid check digit.
    /// </summary>
    public const string ValidUid = "CHE-116.281.710 MWST";

    /// <summary>
    /// Initializes a new instance of the <see cref="SwissVatHarness"/> class.
    /// </summary>
    public SwissVatHarness()
    {
        Tenant = new Tenant("Muster", "Muster SA", "CH", "CHF");
        Tenants = new InMemoryRepository<Tenant>(Tenant);
        TenantProvider.SetupGet(p => p.TenantId).Returns(Tenant.Id);
        Clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 4, 10, 8, 0, 0, DateTimeKind.Utc));
    }

    /// <summary>Gets the tenant.</summary>
    public Tenant Tenant { get; }

    /// <summary>Gets the tenants.</summary>
    public InMemoryRepository<Tenant> Tenants { get; }

    /// <summary>Gets the configurations.</summary>
    public InMemoryRepository<SwissVatConfig> Configs { get; } = new();

    /// <summary>Gets the returns.</summary>
    public InMemoryRepository<SwissVatReturn> Returns { get; } = new();

    /// <summary>Gets the reverse-charge entries.</summary>
    public InMemoryRepository<SwissVatBezugsteuerEntry> Entries { get; } = new();

    /// <summary>Gets the adjustments.</summary>
    public InMemoryRepository<SwissVatInputTaxAdjustment> Adjustments { get; } = new();

    /// <summary>Gets the exports.</summary>
    public InMemoryRepository<SwissVatXmlExport> Exports { get; } = new();

    /// <summary>Gets the invoices.</summary>
    public InMemoryRepository<Invoice> Invoices { get; } = new();

    /// <summary>Gets the invoice lines.</summary>
    public InMemoryRepository<InvoiceItem> Items { get; } = new();

    /// <summary>Gets the supplier invoices.</summary>
    public InMemoryRepository<PassiveInvoice> SupplierInvoices { get; } = new();

    /// <summary>Gets the translator; it knows no key unless a test sets one up.</summary>
    public Mock<ITranslator> Translator { get; } = new();

    /// <summary>Gets the tenant provider.</summary>
    public Mock<ITenantProvider> TenantProvider { get; } = new();

    /// <summary>Gets the clock.</summary>
    public Mock<IDateTimeProvider> Clock { get; } = new();

    /// <summary>Gets the current user.</summary>
    public Mock<ICurrentUserService> User { get; } = new();

    /// <summary>Gets the unit of work.</summary>
    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    /// <summary>Gets the configuration provider.</summary>
    public SwissVatConfigProvider ConfigProvider => new(Configs);

    /// <summary>Gets the reader of the source movements.</summary>
    public SwissVatLedgerReader Reader => new(Invoices, Items, SupplierInvoices);

    /// <summary>Gets the taxpayer.</summary>
    public SwissVatTaxpayer Taxpayer => new(Tenants, TenantProvider.Object);

    /// <summary>Gets the quadratura translator.</summary>
    public SwissVatQuadraturaTranslator QuadraturaTranslator => new(Translator.Object);

    /// <summary>Gets the calculation service.</summary>
    public SwissVatReturnCalculationService Calculation => new(Returns, Entries, Adjustments, ConfigProvider, Reader, Taxpayer, QuadraturaTranslator);

    /// <summary>Gets the XML preparer.</summary>
    public SwissVatXmlPreparer Preparer => new(ConfigProvider, Taxpayer, QuadraturaTranslator, Translator.Object);

    /// <summary>
    /// Saves a configuration.
    /// </summary>
    /// <param name="values">The values.</param>
    public void Configure(SwissVatConfigValues values) => Configs.Items.Add(new SwissVatConfig(values));

    /// <summary>
    /// Adds an invoice with one line.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="net">The line total.</param>
    /// <param name="type">The invoice type.</param>
    /// <param name="rate">The exchange rate.</param>
    /// <returns>The invoice.</returns>
    public Invoice AddInvoice(DateOnly date, decimal net, string type = InvoiceTypes.Standard, decimal rate = 1m)
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-" + Guid.NewGuid().ToString("N")[..8], type, date, "CHF");
        invoice.SetExchangeRate(rate, "manual");
        Invoices.Items.Add(invoice);
        var item = new InvoiceItem(invoice.Id, "Service", 1m, net, 8.1m);
        item.SetAmounts(0m, net);
        Items.Items.Add(item);
        return invoice;
    }

    /// <summary>
    /// Adds a supplier invoice.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="net">The net total.</param>
    /// <param name="tax">The VAT.</param>
    /// <param name="documentType">The document type.</param>
    /// <returns>The supplier invoice.</returns>
    public PassiveInvoice AddSupplierInvoice(DateOnly date, decimal net, decimal tax, string documentType = PassiveInvoiceStatuses.InvoiceDocumentType)
    {
        var invoice = new PassiveInvoice(Guid.NewGuid(), "SUP-" + Guid.NewGuid().ToString("N")[..8], date);
        invoice.SetKind(documentType, "CHF");
        invoice.SetAmounts(net + tax, net, tax, 0m, 0m, 0m);
        SupplierInvoices.Items.Add(invoice);
        return invoice;
    }

    /// <summary>
    /// Adds a manual reverse-charge entry of 100 CHF.
    /// </summary>
    /// <param name="date">The invoice date.</param>
    /// <param name="confirmed">Whether it is confirmed.</param>
    /// <returns>The entry.</returns>
    public SwissVatBezugsteuerEntry AddEntry(DateOnly date, bool confirmed = true)
    {
        var entry = new SwissVatBezugsteuerEntry(new SwissVatBezugsteuerValues(null, null, null, "ACME", "DE", null, "B-1", date, "consulting", "Advice", "CHF", 100m, 1m, 100m, 8.1m, 8.1m, 8.1m, "383", "manual", null));
        if (confirmed)
        {
            entry.Confirm(Guid.NewGuid(), DateTime.UtcNow);
        }

        Entries.Items.Add(entry);
        return entry;
    }

    /// <summary>
    /// Adds a self-consumption adjustment of 10 CHF (box 415).
    /// </summary>
    /// <param name="date">The effective date.</param>
    /// <param name="approved">Whether it is approved.</param>
    /// <returns>The adjustment.</returns>
    public SwissVatInputTaxAdjustment AddAdjustment(DateOnly date, bool approved = true)
    {
        var adjustment = new SwissVatInputTaxAdjustment(new InputTaxAdjustmentValues("autoconsumo", date, null, "Laptop", null, null, null, null, null, 10m, null));
        if (approved)
        {
            adjustment.Approve(Guid.NewGuid());
        }

        Adjustments.Items.Add(adjustment);
        return adjustment;
    }

    /// <summary>
    /// Calculates the first quarter of 2026 and returns the stored return.
    /// </summary>
    /// <param name="command">The command; the plain quarter when omitted.</param>
    /// <returns>The return.</returns>
    public Task<SwissVatReturn> CalculateAsync(CalculateSwissVatPeriodCommand? command = null) =>
        Calculation.CalculateAsync(command ?? new CalculateSwissVatPeriodCommand { FiscalYear = 2026, PeriodNumber = 1 }, CancellationToken.None);
}
