// <copyright file="ListSlotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Handles <see cref="ListSlotsQuery"/>.
/// </summary>
/// <param name="lookup">Reads the slots.</param>
public sealed class ListSlotsQueryHandler(SlotLookup lookup) : IRequestHandler<ListSlotsQuery, IReadOnlyList<SlotDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SlotDto>> Handle(ListSlotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<SlotDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var slots = await lookup.AllAsync(cancellationToken).ConfigureAwait(false);
        return [.. slots.Select(SlotDto.From)];
    }
}
