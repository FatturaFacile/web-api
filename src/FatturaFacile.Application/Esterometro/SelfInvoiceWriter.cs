// <copyright file="SelfInvoiceWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Stores a self-invoice (Laravel "persistSelfInvoice"): the number of the year, the deadline, the amounts in euro of each line and
/// of the document, and the first event of the history. Call it inside a transaction.
/// </summary>
/// <param name="invoices">The self-invoices.</param>
/// <param name="lines">The lines.</param>
/// <param name="logs">The history.</param>
/// <param name="settingsReader">The settings.</param>
/// <param name="tenants">The company.</param>
/// <param name="queries">The query executor.</param>
/// <param name="sdiSequence">The sequence whose lock serializes the numbering of a company.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of a store.")]
public sealed class SelfInvoiceWriter(
    IRepository<SelfInvoice> invoices,
    IRepository<SelfInvoiceLine> lines,
    IRepository<SelfInvoiceSdiLog> logs,
    SelfInvoiceSettingsReader settingsReader,
    SelfInvoiceTenants tenants,
    IQueryExecutor queries,
    ISdiProgressiveSequence sdiSequence,
    IUnitOfWork unitOfWork)
{
    /// <summary>Stores the self-invoice and its lines.</summary>
    /// <param name="draft">The header.</param>
    /// <param name="drafts">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored self-invoice, as a draft.</returns>
    public Task<SelfInvoice> StoreAsync(SelfInvoiceDraft draft, IReadOnlyList<SelfInvoiceLineDraft> drafts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentNullException.ThrowIfNull(drafts);
        return StoreCoreAsync(draft, drafts, cancellationToken);
    }

    private static decimal Round(decimal amount, int decimals = 2) => Math.Round(amount, decimals, MidpointRounding.AwayFromZero);

    private static SelfInvoiceLine BuildLine(SelfInvoiceLineDraft draft, decimal rate)
    {
        var taxable = Round(draft.TaxableAmountOriginal * rate);
        var vat = Round(taxable * (draft.VatRate / 100m));
        var percent = Math.Clamp(draft.DeductibilityPercent, 0m, 100m);
        var deductible = Round(vat * (percent / 100m));
        return new SelfInvoiceLine
        {
            PassiveInvoiceLineId = draft.PassiveInvoiceLineId,
            LineNumber = draft.LineNumber,
            Description = draft.Description,
            TransactionNature = draft.TransactionNature,
            Quantity = draft.Quantity,
            UnitPriceOriginal = draft.UnitPriceOriginal,
            UnitPriceEur = Round(draft.UnitPriceOriginal * rate, 4),
            TaxableAmountOriginal = draft.TaxableAmountOriginal,
            TaxableAmountEur = taxable,
            SourceVatNature = draft.SourceVatNature,
            VatRate = draft.VatRate,
            VatNature = draft.VatNature,
            VatAmountEur = vat,
            DeductibilityPercent = percent,
            DeductibleVatEur = deductible,
            NonDeductibleVatEur = Round(vat - deductible),
            CostAccountId = draft.CostAccountId,
            NormativeReference = draft.NormativeReference,
        };
    }

    private async Task<SelfInvoice> StoreCoreAsync(SelfInvoiceDraft draft, IReadOnlyList<SelfInvoiceLineDraft> drafts, CancellationToken cancellationToken)
    {
        var settings = await settingsReader.FindAsync(cancellationToken).ConfigureAwait(false);
        var tenant = await tenants.RequireAsync(cancellationToken).ConfigureAwait(false);
        var year = draft.IntegrationDate.Year;

        // The write lock on the company row serializes the allocation of the number: a concurrent request waits for the commit and then reads the new maximum.
        await sdiSequence.LockAsync(tenant.Id, cancellationToken).ConfigureAwait(false);
        var last = await queries.ToListAsync(
            invoices.Query().Where(i => i.FiscalYear == year).OrderByDescending(i => i.SequentialNumber).Select(i => i.SequentialNumber).Take(1),
            cancellationToken).ConfigureAwait(false);
        var sequence = (last.Count == 0 ? 0 : last[0]) + 1;
        var padding = settings?.NumberingPadding ?? 5;
        var number = string.Create(CultureInfo.InvariantCulture, $"{settings?.NumberingPrefix ?? SelfInvoiceSetting.DefaultPrefix}{year}-{sequence.ToString(CultureInfo.InvariantCulture).PadLeft(padding, '0')}");
        var recipient = SelfInvoiceSetting.DefaultRecipient;
        if (settings is { UseTenantSdiCode: true } && !string.IsNullOrWhiteSpace(tenant.SdiCode))
        {
            recipient = tenant.SdiCode;
        }
        else if (settings?.DefaultRecipientCode.Length > 0)
        {
            recipient = settings.DefaultRecipientCode;
        }

        var rows = drafts.Select(d => BuildLine(d, draft.Rate.Rate)).ToList();
        var taxable = Round(rows.Sum(r => r.TaxableAmountEur));
        var vat = Round(rows.Sum(r => r.VatAmountEur));
        var invoice = new SelfInvoice
        {
            PassiveInvoiceId = draft.PassiveInvoiceId,
            SupplierId = draft.SupplierId,
            DocumentType = draft.DocumentType,
            SuggestedDocumentType = draft.SuggestedDocumentType,
            IsTypeOverridden = draft.IsTypeOverridden,
            OverrideReason = draft.OverrideReason,
            ComplianceWarnings = SelfInvoiceJson.WriteWarnings(draft.Warnings),
            Status = SelfInvoiceStatuses.Draft,
            SdiStatus = SdiTransmissionStatuses.Draft,
            DocumentNumber = number,
            FiscalYear = year,
            SequentialNumber = sequence,
            SectionalCode = settings?.SalesVatSectionCode ?? SelfInvoiceSetting.DefaultSalesSection,
            IntegrationDate = draft.IntegrationDate,
            OperationDate = draft.OperationDate,
            ReceiptDate = draft.ReceiptDate,
            TransmissionDeadlineDate = SelfInvoiceDeadlines.ComputeTransmissionDeadline(draft.DocumentType, draft.IntegrationDate, draft.OperationDate, draft.ReceiptDate, draft.RegularizationTrigger),
            RegularizationTrigger = draft.RegularizationTrigger,
            SupplierCountryCode = draft.SupplierCountryCode,
            SupplierRegion = draft.SupplierRegion,
            SupplierName = draft.SupplierName,
            SupplierVatNumber = draft.SupplierVatNumber,
            SupplierFiscalCode = draft.SupplierFiscalCode,
            SupplierAddress = SelfInvoiceJson.WriteAddress(draft.SupplierAddress),
            OriginalInvoiceNumber = draft.OriginalInvoiceNumber,
            OriginalInvoiceDate = draft.OriginalInvoiceDate,
            OriginalSdiIdentifier = draft.OriginalSdiIdentifier,
            OriginalCurrency = draft.OriginalCurrency,
            OriginalNetAmount = draft.OriginalNetAmount,
            OriginalVatAmount = draft.OriginalVatAmount,
            OriginalGrossAmount = draft.OriginalGrossAmount,
            ExchangeRate = draft.Rate.Rate,
            ExchangeRateDate = draft.Rate.Date,
            ExchangeRateSource = draft.Rate.Source,
            Currency = "EUR",
            TaxableAmountEur = taxable,
            VatAmountEur = vat,
            DeductibleVatEur = Round(rows.Sum(r => r.DeductibleVatEur)),
            NonDeductibleVatEur = Round(rows.Sum(r => r.NonDeductibleVatEur)),
            GrossAmountEur = Round(taxable + vat),
            SoggettoEmittente = draft.SoggettoEmittente,
            RecipientCode = recipient,
            SdiProgressive = sequence.ToString(CultureInfo.InvariantCulture).PadLeft(5, '0'),
            Notes = draft.Notes,
        };
        await invoices.AddAsync(invoice, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            row.SelfInvoiceId = invoice.Id;
            await lines.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        await logs.AddAsync(new SelfInvoiceSdiLog { SelfInvoiceId = invoice.Id, EventType = "CREATED", ToStatus = SelfInvoiceStatuses.Draft }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return invoice;
    }
}
