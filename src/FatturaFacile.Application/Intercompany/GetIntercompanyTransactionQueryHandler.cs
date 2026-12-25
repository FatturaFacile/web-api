// <copyright file="GetIntercompanyTransactionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyTransactionQuery"/>.
/// </summary>
/// <param name="access">The transaction access.</param>
/// <param name="events">The log.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetIntercompanyTransactionQueryHandler(
    IntercompanyTransactionAccess access,
    IRepository<IntercompanySyncEvent> events,
    IntercompanyPresenter presenter,
    IMapper mapper)
    : IRequestHandler<GetIntercompanyTransactionQuery, IntercompanyTransactionDto>
{
    /// <inheritdoc />
    public Task<IntercompanyTransactionDto> Handle(GetIntercompanyTransactionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyTransactionDto> HandleCoreAsync(GetIntercompanyTransactionQuery request, CancellationToken cancellationToken)
    {
        var (link, _) = await access.GetAsync(request.Id, expectedVersion: null, cancellationToken).ConfigureAwait(false);
        var rows = await events.ListAsync(e => e.TransactionId == link.Id, cancellationToken).ConfigureAwait(false);
        var dto = await presenter.TransactionAsync(link, cancellationToken).ConfigureAwait(false);
        return dto with { Events = [.. rows.OrderBy(e => e.OccurredAt).ThenBy(e => e.Id).Select(mapper.Map<IntercompanySyncEventDto>)] };
    }
}
