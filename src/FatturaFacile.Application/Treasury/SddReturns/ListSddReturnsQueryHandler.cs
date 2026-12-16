// <copyright file="ListSddReturnsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddReturns;

/// <summary>Handles <see cref="ListSddReturnsQuery"/>: at most <see cref="Limit"/> returns.</summary>
/// <param name="events">The returns.</param>
public sealed class ListSddReturnsQueryHandler(IRepository<SddReturnEvent> events) : IRequestHandler<ListSddReturnsQuery, IReadOnlyList<SddReturnEventDto>>
{
    /// <summary>The most returns listed.</summary>
    public const int Limit = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<SddReturnEventDto>> Handle(ListSddReturnsQuery request, CancellationToken cancellationToken) =>
        HandleCoreAsync(cancellationToken);

    private async Task<IReadOnlyList<SddReturnEventDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var all = await events.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. all.OrderByDescending(e => e.ProcessedAt).ThenByDescending(e => e.Id).Take(Limit).Select(SddReturnEventDto.From)];
    }
}
