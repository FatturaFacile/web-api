// <copyright file="ExploreMarginsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Handles <see cref="ExploreMarginsQuery"/>.</summary>
/// <param name="explorer">The explorer.</param>
public sealed class ExploreMarginsQueryHandler(MarginExplorer explorer) : IRequestHandler<ExploreMarginsQuery, MarginExploreDto>
{
    /// <inheritdoc/>
    public Task<MarginExploreDto> Handle(ExploreMarginsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return explorer.ExploreAsync(request.Filter, pageSize: null, cancellationToken);
    }
}
