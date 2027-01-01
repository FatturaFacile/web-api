// <copyright file="IntercompanyMirrorDocuments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Procurement.Approvals;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Writes the supplier documents that mirror issued documents. Every method works on the books of the active tenant, so the
/// caller switches to the receiving entity first.
/// </summary>
/// <param name="passives">The supplier documents and their lines.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="journal">The ledger posting of supplier documents.</param>
/// <param name="accounting">The accounting currency.</param>
/// <param name="rates">The exchange rates.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="approvals">Sets the approval state of a new mirror.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the mirror documents.")]
public sealed class IntercompanyMirrorDocuments(
    PassiveInvoiceRepositories passives,
    IRepository<Contact> contacts,
    IPassiveInvoiceJournalPoster journal,
    AccountingCurrency accounting,
    InvoiceExchangeRateFreezer rates,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork,
    SupplierInvoiceApprovalFlagger approvals)
{
    private const string DebitNoteDocumentType = "TD05";
    private const string ReversalPrefix = "REV-";
    private const string ReversalHashSuffix = "-rev";

    /// <summary>Creates the draft mirror of a document, or returns the one that is already there.</summary>
    /// <param name="link">The transaction link.</param>
    /// <param name="source">The issued document.</param>
    /// <param name="supplierId">The contact that stands for the issuing entity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supplier document.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">When the books cannot take the document.</exception>
    public Task<PassiveInvoice> CreateAsync(IntercompanyTransactionLink link, IntercompanySourceDocument source, Guid supplierId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(link);
        ArgumentNullException.ThrowIfNull(source);
        return CreateCoreAsync(link, source, supplierId, cancellationToken);
    }

    /// <summary>Posts a mirror to the ledger, once.</summary>
    /// <param name="documentId">The supplier document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the document is posted.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">When the books cannot take the document.</exception>
    public async Task PostAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var passive = await passives.Invoices.GetByIdAsync(documentId, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.SourceMissing();
        if (passive.GlJournalEntryId is null)
        {
            await PostAndSaveAsync(passive, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Removes a draft mirror, or offsets a posted one with a credit note.</summary>
    /// <param name="link">The transaction link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The offsetting document, when one was needed.</returns>
    public Task<Guid?> RemoveAsync(IntercompanyTransactionLink link, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(link);
        return RemoveCoreAsync(link, cancellationToken);
    }

    private static string DocumentTypeOf(string kind) => kind switch
    {
        IntercompanyVocabulary.CreditNote => PassiveInvoiceStatuses.CreditNoteDocumentType,
        IntercompanyVocabulary.DebitNote => DebitNoteDocumentType,
        _ => PassiveInvoiceStatuses.InvoiceDocumentType,
    };

    private async Task<PassiveInvoice> CreateCoreAsync(IntercompanyTransactionLink link, IntercompanySourceDocument source, Guid supplierId, CancellationToken cancellationToken)
    {
        if (!await contacts.AnyAsync(c => c.Id == supplierId, cancellationToken).ConfigureAwait(false))
        {
            throw IntercompanyErrors.PartyLinkMissing();
        }

        var invoice = source.Invoice;
        var hash = link.PairId.ToString();
        var existing = (await passives.Invoices.ListAsync(p => p.DocumentHash == hash, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            return existing;
        }

        var passive = new PassiveInvoice(supplierId, invoice.InvoiceNumber, invoice.Date);
        passive.AssignTenant(link.MirrorTenantId);
        passive.SetKind(DocumentTypeOf(link.DocumentType), invoice.Currency);
        passive.SetTerms(invoice.DueDate, await ExchangeRateAsync(source, cancellationToken).ConfigureAwait(false));
        var gross = Math.Abs(invoice.TotalGross);
        var net = Math.Abs(invoice.TotalNet);
        var tax = Math.Abs(invoice.TotalTax);
        passive.SetAmounts(gross, net, tax, splitPaymentTax: 0m, stampDuty: Math.Max(0m, gross - net - tax), withholdingTax: 0m);
        passive.SetSource(hash, sdiFileName: null, xmlPayload: null, qrRawPayload: null);
        await approvals.FlagAsync(passive, cancellationToken).ConfigureAwait(false);
        await passives.Invoices.AddAsync(passive, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return passive;
    }

    private async Task<Guid?> RemoveCoreAsync(IntercompanyTransactionLink link, CancellationToken cancellationToken)
    {
        var passive = link.MirrorDocumentId is { } id ? await passives.Invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (passive is null)
        {
            return null;
        }

        if (passive.GlJournalEntryId is null)
        {
            passives.Invoices.Remove(passive);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return null;
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var offset = new PassiveInvoice(passive.SupplierId, ReversalPrefix + passive.InvoiceNumber, today);
        offset.AssignTenant(link.MirrorTenantId);
        offset.SetKind(PassiveInvoiceStatuses.CreditNoteDocumentType, passive.Currency);
        offset.SetTerms(dueDate: null, passive.ExchangeRate);
        offset.SetAmounts(passive.TotalAmount, passive.TotalNet, passive.TotalTax, splitPaymentTax: 0m, passive.StampDutyAmount, withholdingTax: 0m);
        offset.SetSource(link.PairId + ReversalHashSuffix, sdiFileName: null, xmlPayload: null, qrRawPayload: null);
        await passives.Invoices.AddAsync(offset, cancellationToken).ConfigureAwait(false);
        await PostAndSaveAsync(offset, cancellationToken).ConfigureAwait(false);
        return offset.Id;
    }

    private async Task PostAndSaveAsync(PassiveInvoice passive, CancellationToken cancellationToken)
    {
        if (await journal.PostAsync(passive, [], cancellationToken).ConfigureAwait(false) is { } entryId)
        {
            passive.LinkJournalEntry(entryId);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<decimal?> ExchangeRateAsync(IntercompanySourceDocument source, CancellationToken cancellationToken)
    {
        var own = await accounting.CodeAsync(cancellationToken).ConfigureAwait(false);
        decimal? rate = null;
        if (!string.Equals(source.Invoice.Currency, own, StringComparison.OrdinalIgnoreCase))
        {
            // The rate of the issuer holds when both entities account in the same currency; otherwise the receiver looks up its own.
            rate = string.Equals(source.AccountingCurrency, own, StringComparison.OrdinalIgnoreCase)
                ? source.Invoice.ExchangeRate
                : (await rates.ResolveAsync(source.Invoice.Currency, source.Invoice.Date, cancellationToken).ConfigureAwait(false)).Rate;
        }

        return rate;
    }
}
