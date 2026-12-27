// <copyright file="ListDueOaiTransmissionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ListDueOaiTransmissionsQuery"/>.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="clock">The clock.</param>
public sealed class ListDueOaiTransmissionsQueryHandler(IRepository<OaiInvoice> invoices, IDateTimeProvider clock)
    : IRequestHandler<ListDueOaiTransmissionsQuery, IReadOnlyList<Guid>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<Guid>> Handle(ListDueOaiTransmissionsQuery request, CancellationToken cancellationToken) => HandleCoreAsync(cancellationToken);

    private async Task<IReadOnlyList<Guid>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var stale = now - OaiInvoiceTransmitter.ClaimTimeout;
        var waiting = await invoices.ListAsync(i => i.State == OaiInvoiceStates.Queued && i.RemoteId == null, cancellationToken).ConfigureAwait(false);
        return [.. waiting.Where(i => i.ClaimedAt is null ? i.NextAttemptAt <= now : i.ClaimedAt < stale).OrderBy(i => i.CreatedAt).Select(i => i.Id)];
    }
}
