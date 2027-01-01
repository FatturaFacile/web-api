// <copyright file="PassiveInvoiceReceiver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Approvals;
using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sdi.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Registers the documents of an incoming FatturaPA file for the active tenant (Laravel "ReceivePassiveInvoice"). The supplier
/// is matched by VAT number (and created when unknown); documents already received (same supplier, number, date, type and
/// total) are returned instead of duplicated; credit notes (TD04) are stored as supplier credit notes. Every new document is
/// booked in the general ledger (<see cref="PassiveInvoiceJournalPoster"/>); the SDI envelope record belongs to a module that is
/// not ported.
/// </summary>
/// <param name="stores">The repositories of the document, its lines and its withholdings.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="hashes">The hash lookup.</param>
/// <param name="costRules">The cost rule applier.</param>
/// <param name="events">The document timeline.</param>
/// <param name="journal">The ledger entry of the document.</param>
/// <param name="envelopes">Keeps the inbound envelope of the file.</param>
/// <param name="approvals">Sets the approval state of the new document.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the reception of a document.")]
public sealed partial class PassiveInvoiceReceiver(
    PassiveInvoiceRepositories stores,
    IRepository<Contact> contacts,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IPassiveInvoiceHashLookup hashes,
    SupplierCostRuleApplier costRules,
    IDocumentEventRecorder events,
    IPassiveInvoiceJournalPoster journal,
    FpaEnvelopeRecorder envelopes,
    SupplierInvoiceApprovalFlagger approvals)
{
    /// <summary>
    /// The message of the error raised when the file is addressed to another company.
    /// </summary>
    public const string RecipientMismatchMessage = "The invoice is addressed to a different VAT number.";

    [GeneratedRegex("^IT", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CountryPrefix { get; }

    /// <summary>
    /// Computes the hash that identifies a document, so it is registered once.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="document">The document.</param>
    /// <returns>The lower case hexadecimal SHA-256 of the supplier, type, number, date and total.</returns>
    public static string HashOf(Guid supplierId, FatturaPaDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var parts = new[]
        {
            supplierId.ToString(),
            document.DocumentType,
            document.Number,
            document.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            document.Total.ToString("F2", CultureInfo.InvariantCulture),
        };
        return Sha256(string.Join('|', parts));
    }

    /// <summary>
    /// Computes the lower case hexadecimal SHA-256 of a text.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The hash.</returns>
    public static string Sha256(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    /// <summary>
    /// Reads a FatturaPA file and registers its documents; nothing is saved.
    /// </summary>
    /// <param name="xml">The file content.</param>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One entry per document of the file.</returns>
    /// <exception cref="BusinessRuleViolationException">The content is not a FatturaPA document.</exception>
    /// <exception cref="RequestValidationException">The file is addressed to another company (error on "file").</exception>
    public Task<IReadOnlyList<ReceivedPassiveInvoice>> ReceiveAsync(string xml, string? fileName, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(xml);
        return ReceiveCoreAsync(xml, fileName, cancellationToken);
    }

    private static string Normalize(string? value) => CountryPrefix.Replace((value ?? string.Empty).Trim(), string.Empty).ToUpperInvariant();

    private static string Money(decimal amount) => amount.ToString("F2", CultureInfo.InvariantCulture);

    private static string WithholdingsJson(IReadOnlyList<FatturaPaWithholding> blocks) =>
        JsonSerializer.Serialize(blocks.Select(block => new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["type"] = block.Type,
            ["amount"] = Money(block.Amount),
            ["rate"] = Money(block.Rate),
            ["reason"] = block.Reason,
            ["taxable"] = Money(block.Taxable),
        }));

    private static void AssertAddressedToTenant(FatturaPaFile file, Tenant tenant)
    {
        var matchesVat = file.RecipientVat is not null && string.Equals(Normalize(file.RecipientVat), Normalize(tenant.VatNumber), StringComparison.Ordinal);
        var matchesFiscalCode = file.RecipientFiscalCode is not null && string.Equals(Normalize(file.RecipientFiscalCode), Normalize(tenant.FiscalCode), StringComparison.Ordinal);
        if (!matchesVat && !matchesFiscalCode)
        {
            throw RequestValidationException.ForField(nameof(file), RecipientMismatchMessage);
        }
    }

    private static string? Truncate(string? name) => name is { Length: > Contact.CompanyNameMaxLength } ? name[..Contact.CompanyNameMaxLength] : name;

    private async Task<IReadOnlyList<ReceivedPassiveInvoice>> ReceiveCoreAsync(string xml, string? fileName, CancellationToken cancellationToken)
    {
        var file = FatturaPaReader.Parse(xml);
        var tenantId = tenantProvider.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), tenantId);
        AssertAddressedToTenant(file, tenant);

        var supplier = await ResolveSupplierAsync(file.Supplier, cancellationToken).ConfigureAwait(false);
        var results = new List<ReceivedPassiveInvoice>();
        var registered = new Dictionary<string, PassiveInvoice>(StringComparer.Ordinal);
        foreach (var document in file.Documents)
        {
            var hash = HashOf(supplier.Id, document);
            var existing = registered.GetValueOrDefault(hash) ?? await hashes.FindAsync(hash, cancellationToken).ConfigureAwait(false);
            if (existing is not null)
            {
                results.Add(new ReceivedPassiveInvoice(existing, Duplicate: true));
                continue;
            }

            var invoice = await RegisterAsync(supplier, document, hash, fileName, xml, tenantId, cancellationToken).ConfigureAwait(false);
            registered[hash] = invoice;
            results.Add(new ReceivedPassiveInvoice(invoice, Duplicate: false));
        }

        return results;
    }

    private async Task<Contact> ResolveSupplierAsync(FatturaPaParty party, CancellationToken cancellationToken)
    {
        Contact? supplier = null;
        if (party.Vat is not null)
        {
            var prefixed = party.Country + party.Vat;
            supplier = (await contacts.ListAsync(c => c.VatNumber == party.Vat || c.VatNumber == prefixed, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        }
        else if (party.FiscalCode is not null)
        {
            supplier = (await contacts.ListAsync(c => c.FiscalCode == party.FiscalCode, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        }

        if (supplier is not null)
        {
            if (string.Equals(supplier.Type, ContactTypes.Client, StringComparison.Ordinal) || string.Equals(supplier.Type, ContactTypes.Customer, StringComparison.Ordinal))
            {
                var tracked = await contacts.GetByIdAsync(supplier.Id, cancellationToken).ConfigureAwait(false) ?? supplier;
                tracked.ChangeType(ContactTypes.Both);
                return tracked;
            }

            return supplier;
        }

        var created = new Contact(ContactTypes.Supplier, party.Country);
        created.SetLegalProfile(legalType: null, Truncate(party.Name.Length > 0 ? party.Name : party.Vat), firstName: null, lastName: null);
        created.SetFiscalIdentifiers(party.Vat, party.FiscalCode, uidNumber: null, eoriNumber: null);
        await contacts.AddAsync(created, cancellationToken).ConfigureAwait(false);
        return created;
    }

    private async Task<PassiveInvoice> RegisterAsync(Contact supplier, FatturaPaDocument document, string hash, string? fileName, string xml, Guid tenantId, CancellationToken cancellationToken)
    {
        var withheld = document.Withholdings.Sum(block => block.Amount);
        var invoice = new PassiveInvoice(supplier.Id, document.Number, document.Date);
        invoice.AssignTenant(tenantId);
        invoice.SetKind(document.DocumentType, document.Currency);
        invoice.SetTerms(document.DueDate, exchangeRate: null);
        invoice.SetAmounts(document.Total, document.Net, document.Tax, document.SplitPaymentTax, document.StampDuty, withheld);
        invoice.SetSource(hash, fileName, xml, qrRawPayload: null);
        invoice.SetWithholdings(document.Withholdings.Count == 0 ? null : WithholdingsJson(document.Withholdings));
        await approvals.FlagAsync(invoice, cancellationToken).ConfigureAwait(false);
        await stores.Invoices.AddAsync(invoice, cancellationToken).ConfigureAwait(false);

        var lines = new List<PassiveInvoiceLine>();
        foreach (var source in document.Lines)
        {
            var line = new PassiveInvoiceLine(invoice.Id, source.LineNumber, source.Description, source.UnitPrice, source.LineTotal, source.TaxRate);
            line.AssignTenant(tenantId);
            line.SetDetails(source.Quantity, source.UnitOfMeasure, source.VatNature);
            line.SetCompetence(source.CompetenceStart, source.CompetenceEnd);
            lines.Add(line);
        }

        await costRules.ApplyAsync(invoice, lines, cancellationToken).ConfigureAwait(false);
        foreach (var line in lines)
        {
            await stores.Lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        foreach (var block in document.Withholdings)
        {
            var withholding = new PassiveInvoiceWithholding(invoice.Id, supplier.Id, block.Type, block.Rate, block.Amount);
            withholding.AssignTenant(tenantId);
            withholding.SetDetails(block.Reason, block.Taxable, document.Date.Year);
            await stores.Withholdings.AddAsync(withholding, cancellationToken).ConfigureAwait(false);
        }

        if (await journal.PostAsync(invoice, lines, cancellationToken).ConfigureAwait(false) is { } entryId)
        {
            invoice.LinkJournalEntry(entryId);
        }

        await events.RecordAsync(
            DocumentTypes.PassiveInvoice,
            invoice.Id,
            "received",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["file_name"] = fileName, ["document_type"] = document.DocumentType },
            cancellationToken).ConfigureAwait(false);
        await envelopes.RecordInboundAsync(invoice, fileName, xml, cancellationToken).ConfigureAwait(false);
        return invoice;
    }
}
