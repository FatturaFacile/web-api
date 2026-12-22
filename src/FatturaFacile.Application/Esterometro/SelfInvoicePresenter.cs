// <copyright file="SelfInvoicePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Builds the representation of the self-invoices: the lines, the history, the deadline urgency and the JSON columns.</summary>
/// <param name="mapper">The mapper.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="lines">The lines.</param>
/// <param name="logs">The history.</param>
public sealed class SelfInvoicePresenter(IMapper mapper, ITenantCalendar calendar, IRepository<SelfInvoiceLine> lines, IRepository<SelfInvoiceSdiLog> logs)
{
    /// <summary>Presents a self-invoice with its lines and its history.</summary>
    /// <param name="invoice">The self-invoice.</param>
    /// <param name="includeXml">Whether the file is written.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representation.</returns>
    public Task<SelfInvoiceDto> PresentDetailAsync(SelfInvoice invoice, bool includeXml, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return PresentDetailCoreAsync(invoice, includeXml, cancellationToken);
    }

    /// <summary>Presents a page of self-invoices with their lines.</summary>
    /// <param name="invoices">The self-invoices.</param>
    /// <param name="includeXml">Whether the files are written.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representations by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, SelfInvoiceDto>> PresentPageAsync(IReadOnlyList<SelfInvoice> invoices, bool includeXml, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoices);
        return PresentPageCoreAsync(invoices, includeXml, cancellationToken);
    }

    private static List<SelfInvoiceLine> Ordered(IEnumerable<SelfInvoiceLine> rows) => [.. rows.OrderBy(l => l.LineNumber).ThenBy(l => l.Id)];

    private SelfInvoiceDto Present(SelfInvoice invoice, DateOnly today, bool includeXml, IEnumerable<SelfInvoiceLine>? lineRows, IEnumerable<SelfInvoiceSdiLog>? logRows)
    {
        var dto = mapper.Map<SelfInvoiceDto>(invoice);
        return dto with
        {
            DocumentTypeLabel = SelfInvoiceDocumentTypes.Description(invoice.DocumentType),
            LegalReference = SelfInvoiceDocumentTypes.LegalReference(invoice.DocumentType),
            ComplianceWarnings = SelfInvoiceJson.ReadWarnings(invoice.ComplianceWarnings),
            DeadlineUrgency = SelfInvoiceDeadlines.ComputeUrgency(invoice.SdiStatus, invoice.TransmissionDeadlineDate, today),
            SupplierAddress = SelfInvoiceJson.ReadAddress(invoice.SupplierAddress),
            XmlContent = includeXml ? invoice.XmlContent : null,
            Lines = lineRows is null ? null : [.. Ordered(lineRows).Select(mapper.Map<SelfInvoiceLineDto>)],
            SdiLogs = logRows is null ? null : [.. logRows.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id).Select(mapper.Map<SelfInvoiceSdiLogDto>)],
        };
    }

    private async Task<SelfInvoiceDto> PresentDetailCoreAsync(SelfInvoice invoice, bool includeXml, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var lineRows = await lines.ListAsync(l => l.SelfInvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false);
        var logRows = await logs.ListAsync(l => l.SelfInvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false);
        return Present(invoice, today, includeXml, lineRows, logRows);
    }

    private async Task<IReadOnlyDictionary<Guid, SelfInvoiceDto>> PresentPageCoreAsync(IReadOnlyList<SelfInvoice> invoices, bool includeXml, CancellationToken cancellationToken)
    {
        if (invoices.Count == 0)
        {
            return new Dictionary<Guid, SelfInvoiceDto>();
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var ids = invoices.Select(i => i.Id).ToList();
        var lineRows = await lines.ListAsync(l => ids.Contains(l.SelfInvoiceId), cancellationToken).ConfigureAwait(false);
        var byInvoice = lineRows.ToLookup(l => l.SelfInvoiceId);
        return invoices.ToDictionary(i => i.Id, i => Present(i, today, includeXml, byInvoice[i.Id], logRows: null));
    }
}
