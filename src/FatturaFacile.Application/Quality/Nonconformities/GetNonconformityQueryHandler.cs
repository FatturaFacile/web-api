// <copyright file="GetNonconformityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Reads a non-conformity with its actions and timeline.</summary>
/// <param name="book">The non-conformities.</param>
public sealed class GetNonconformityQueryHandler(NonconformityBook book) : IRequestHandler<GetNonconformityQuery, NonconformityDto>
{
    /// <inheritdoc/>
    public Task<NonconformityDto> Handle(GetNonconformityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NonconformityDto> HandleCoreAsync(GetNonconformityQuery request, CancellationToken cancellationToken)
    {
        var record = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var today = await book.TodayAsync(cancellationToken).ConfigureAwait(false);
        var actions = await book.ActionsAsync(record.Id, cancellationToken).ConfigureAwait(false);
        return book.Describe(record, today) with
        {
            CapaActions = [.. actions.Select(a => book.Describe(a, today))],
            Events = await book.Journal.TimelineAsync(record.Id, cancellationToken).ConfigureAwait(false),
        };
    }
}
