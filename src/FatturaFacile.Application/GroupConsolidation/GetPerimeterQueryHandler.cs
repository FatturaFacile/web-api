// <copyright file="GetPerimeterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="GetPerimeterQuery"/>.</summary>
/// <param name="views">The views.</param>
public sealed class GetPerimeterQueryHandler(PerimeterViews views)
    : IRequestHandler<GetPerimeterQuery, PerimeterDto>
{
    /// <inheritdoc/>
    public Task<PerimeterDto> Handle(GetPerimeterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PerimeterDto> HandleCoreAsync(GetPerimeterQuery request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(perimeter, cancellationToken).ConfigureAwait(false);
    }
}
