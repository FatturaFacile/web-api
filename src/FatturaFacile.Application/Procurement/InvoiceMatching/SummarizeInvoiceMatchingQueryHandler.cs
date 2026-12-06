// <copyright file="SummarizeInvoiceMatchingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Handles <see cref="SummarizeInvoiceMatchingQuery"/>.
/// </summary>
/// <param name="runs">The matching runs.</param>
public sealed class SummarizeInvoiceMatchingQueryHandler(IRepository<InvoiceMatchingRun> runs) : IRequestHandler<SummarizeInvoiceMatchingQuery, InvoiceMatchSummaryDto>
{
    /// <inheritdoc/>
    public Task<InvoiceMatchSummaryDto> Handle(SummarizeInvoiceMatchingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<InvoiceMatchSummaryDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        InvoiceMatchPresenter.Summarize(await runs.ListAsync(r => r.IsCurrent, cancellationToken).ConfigureAwait(false));
}
