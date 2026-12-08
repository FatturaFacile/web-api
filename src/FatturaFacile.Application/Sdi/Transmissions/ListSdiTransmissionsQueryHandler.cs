// <copyright file="ListSdiTransmissionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Transmissions;

/// <summary>
/// Handles <see cref="ListSdiTransmissionsQuery"/>.
/// </summary>
/// <param name="metadataStore">The SDI state of the invoices.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="logs">The exchanges with the channel.</param>
/// <param name="executor">Runs the queries.</param>
public sealed class ListSdiTransmissionsQueryHandler(
    IRepository<SdiInvoiceMetadata> metadataStore,
    IRepository<Invoice> invoices,
    IRepository<SdiOutboundLog> logs,
    IQueryExecutor executor)
    : IRequestHandler<ListSdiTransmissionsQuery, GridPagedResult<SdiTransmissionDto>>
{
    private const int DefaultPerPage = 25;

    /// <inheritdoc />
    public Task<GridPagedResult<SdiTransmissionDto>> Handle(ListSdiTransmissionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsFailed(SdiInvoiceMetadata state) => string.Equals(state.SdiStatus, SdiInvoiceStatuses.Failed, StringComparison.Ordinal);

    private async Task<GridPagedResult<SdiTransmissionDto>> HandleCoreAsync(ListSdiTransmissionsQuery request, CancellationToken cancellationToken)
    {
        var states = metadataStore.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            states = states.Where(m => m.SdiStatus == request.Status);
        }

        var documents = invoices.Query();
        if (!string.IsNullOrEmpty(request.Search))
        {
            documents = documents.Where(i => i.InvoiceNumber.Contains(request.Search));
        }

        var query = states.Join(documents, m => m.InvoiceId, i => i.Id, (m, i) => new { State = m, Invoice = i });
        var perPage = request.PerPage ?? DefaultPerPage;
        var page = Math.Max(1, request.Page ?? 1);
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var skip = (int)Math.Min((page - 1L) * perPage, int.MaxValue);
        var rows = await executor
            .ToListAsync(query.OrderByDescending(r => r.State.SentAt).ThenByDescending(r => r.State.Id).Skip(skip).Take(perPage), cancellationToken)
            .ConfigureAwait(false);

        var failed = rows.Where(r => IsFailed(r.State)).Select(r => (Guid?)r.State.InvoiceId).ToList();
        var errors = new Dictionary<Guid, string?>();
        if (failed.Count > 0)
        {
            var entries = await logs
                .ListAsync(l => l.Status == SdiOutboundLog.Failed && failed.Contains(l.InvoiceId), cancellationToken)
                .ConfigureAwait(false);
            foreach (var entry in entries.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id))
            {
                errors[entry.InvoiceId!.Value] = entry.Error;
            }
        }

        List<SdiTransmissionDto> items =
        [
            .. rows.Select(r => new SdiTransmissionDto(
                r.State.Id,
                r.State.InvoiceId,
                r.Invoice.InvoiceNumber,
                r.Invoice.Date,
                r.Invoice.TotalGross,
                r.Invoice.Currency,
                r.State.SdiStatus,
                r.State.SdiIdentifier,
                r.State.FileName,
                r.State.SentAt,
                r.State.DeliveredAt,
                IsFailed(r.State) ? errors.GetValueOrDefault(r.State.InvoiceId) : null,
                IsFailed(r.State))),
        ];
        return new GridPagedResult<SdiTransmissionDto>(items, total, page, perPage);
    }
}
