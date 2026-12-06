// <copyright file="ListInvoiceMatchHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Handles <see cref="ListInvoiceMatchHistoryQuery"/>.
/// </summary>
/// <param name="runs">The matching runs.</param>
/// <param name="reader">The run reader.</param>
public sealed class ListInvoiceMatchHistoryQueryHandler(IRepository<InvoiceMatchingRun> runs, InvoiceMatchReader reader)
    : IRequestHandler<ListInvoiceMatchHistoryQuery, IReadOnlyList<InvoiceMatchRunDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<InvoiceMatchRunDto>> Handle(ListInvoiceMatchHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<InvoiceMatchRunDto>> HandleCoreAsync(ListInvoiceMatchHistoryQuery request, CancellationToken cancellationToken)
    {
        var invoiceId = request.InvoiceId;
        var rows = (await runs.ListAsync(r => r.PassiveInvoiceId == invoiceId, cancellationToken).ConfigureAwait(false)).OrderByDescending(r => r.EvaluatedAt).ThenByDescending(r => r.Id).ToList();
        return await reader.PresentAsync(rows, cancellationToken).ConfigureAwait(false);
    }
}
