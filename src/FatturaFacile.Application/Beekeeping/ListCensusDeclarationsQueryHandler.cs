// <copyright file="ListCensusDeclarationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="ListCensusDeclarationsQuery"/>.
/// </summary>
/// <param name="declarations">The declarations.</param>
/// <param name="clock">The clock.</param>
public sealed class ListCensusDeclarationsQueryHandler(IRepository<CensusDeclaration> declarations, IDateTimeProvider clock)
    : IRequestHandler<ListCensusDeclarationsQuery, IReadOnlyList<CensusDeclarationDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<CensusDeclarationDto>> Handle(ListCensusDeclarationsQuery request, CancellationToken cancellationToken)
    {
        var found = await declarations.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        return found
            .OrderByDescending(d => d.CensusYear)
            .ThenBy(d => d.Country, StringComparer.Ordinal)
            .Select(d => CensusViews.Create(d, today))
            .ToList();
    }
}
