// <copyright file="GetConsolidationValidationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="GetConsolidationValidationQuery"/>.</summary>
/// <param name="views">The views.</param>
/// <param name="validation">The validation.</param>
public sealed class GetConsolidationValidationQueryHandler(PerimeterViews views, GroupValidationService validation)
    : IRequestHandler<GetConsolidationValidationQuery, ConsolidationValidationDto>
{
    /// <inheritdoc/>
    public Task<ConsolidationValidationDto> Handle(GetConsolidationValidationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsolidationValidationDto> HandleCoreAsync(GetConsolidationValidationQuery request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var (report, _) = await validation.CheckAsync(perimeter, cancellationToken).ConfigureAwait(false);
        return report;
    }
}
