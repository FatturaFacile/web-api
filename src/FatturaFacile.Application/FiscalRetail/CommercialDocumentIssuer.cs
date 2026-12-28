// <copyright file="CommercialDocumentIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Settings.DocumentQuota;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>
/// Numbers and stores commercial documents. A document is never edited: every correction is a new document that refers to the
/// original. The document is stored as pending; the caller transmits it after the commit.
/// </summary>
/// <param name="documents">The documents.</param>
/// <param name="lines">The lines.</param>
/// <param name="days">The daily rows.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="usage">The document counter.</param>
/// <param name="dayLock">The day lock.</param>
/// <param name="sequence">The document series.</param>
/// <param name="gateway">The channel.</param>
/// <param name="calendar">The calendar of the tenant.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one issue path, injected.")]
public sealed class CommercialDocumentIssuer(
    IRepository<CommercialDocument> documents,
    IRepository<CommercialDocumentLine> lines,
    IRepository<DailyCorrispettivo> days,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IDocumentUsageCounter usage,
    CorrispettiviDayLock dayLock,
    IDocumentSequence sequence,
    ICorrispettiviGateway gateway,
    ITenantCalendar calendar)
{
    private const string SeriesType = "commercial_document";

    /// <summary>Takes the lock of today; a transaction must be open. Corrections read their original after it.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Today on the calendar of the company.</returns>
    public async Task<DateOnly> LockTodayAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        await dayLock.AcquireAsync(today, cancellationToken).ConfigureAwait(false);
        return today;
    }

    /// <summary>Adds a numbered document to the open transaction; nothing is saved.</summary>
    /// <param name="draft">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The numbered document.</returns>
    /// <exception cref="BusinessRuleViolationException">The day is closed, the channel or the quota refuses.</exception>
    public Task<CommercialDocument> StageAsync(CommercialDocumentDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return StageCoreAsync(draft, cancellationToken);
    }

    private async Task<CommercialDocument> StageCoreAsync(CommercialDocumentDraft draft, CancellationToken cancellationToken)
    {
        var today = await LockTodayAsync(cancellationToken).ConfigureAwait(false);
        if (await days.AnyAsync(d => d.BusinessDate == today, cancellationToken).ConfigureAwait(false))
        {
            throw new BusinessRuleViolationException("corrispettivi_day_closed", "This day is already closed.");
        }

        if (string.Equals(draft.DocumentType, CommercialDocument.SaleType, StringComparison.Ordinal))
        {
            await EnsureQuotaAsync(today.Year, cancellationToken).ConfigureAwait(false);
        }

        gateway.EnsureAvailable();
        var number = await sequence.NextAsync(SeriesType, today.Year, cancellationToken).ConfigureAwait(false);
        var document = new CommercialDocument(draft.DocumentType, today.Year, number.SequentialNumber, number.Number, today)
        {
            PosSaleId = draft.PosSaleId,
            RelatedDocumentId = draft.RelatedDocumentId,
            PaymentMethod = draft.PaymentMethod,
            CustomerId = draft.CustomerId,
            CustomerFiscalCode = draft.CustomerFiscalCode,
            CustomerVatNumber = draft.CustomerVatNumber,
            Gateway = gateway.Name,
            TransmissionKey = Guid.NewGuid(),
        };
        var net = draft.Lines.Sum(l => l.NetAmount);
        var tax = draft.Lines.Sum(l => l.TaxAmount);
        document.SetTotals(net, tax, net + tax);
        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        var position = 0;
        foreach (var line in draft.Lines)
        {
            await lines.AddAsync(
                new CommercialDocumentLine
                {
                    CommercialDocumentId = document.Id,
                    SourceLineId = line.SourceLineId,
                    Description = line.Description,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    TaxRate = line.TaxRate,
                    VatNature = line.VatNature,
                    NetAmount = line.NetAmount,
                    TaxAmount = line.TaxAmount,
                    GrossAmount = line.NetAmount + line.TaxAmount,
                    Position = position++,
                },
                cancellationToken).ConfigureAwait(false);
        }

        return document;
    }

    private async Task EnsureQuotaAsync(int year, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);
        if (tenant?.DocumentQuotaPoints is not { } limit)
        {
            return;
        }

        var invoices = await usage.CountInvoicesAsync(year, cancellationToken).ConfigureAwait(false);
        var commercial = await usage.CountCommercialDocumentsAsync(year, cancellationToken).ConfigureAwait(false);
        var used = (invoices * GetDocumentQuotaQueryHandler.InvoicePoints) + (commercial * GetDocumentQuotaQueryHandler.CommercialDocumentPoints);
        if (used + GetDocumentQuotaQueryHandler.CommercialDocumentPoints > limit)
        {
            throw new BusinessRuleViolationException(
                "fiscal_document_quota_exceeded",
                "The yearly document limit is reached.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["used"] = used, ["limit"] = limit });
        }
    }
}
