// <copyright file="GetPpeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Handles <see cref="GetPpeQuery"/>.
/// </summary>
/// <param name="lookup">Finds the item.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPpeQueryHandler(PpeLookup lookup, IDateTimeProvider clock) : IRequestHandler<GetPpeQuery, PpeDto>
{
    /// <inheritdoc/>
    public Task<PpeDto> Handle(GetPpeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PpeDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var asset = await lookup.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return PpeDto.From(asset, DateOnly.FromDateTime(clock.UtcNow));
    }
}
