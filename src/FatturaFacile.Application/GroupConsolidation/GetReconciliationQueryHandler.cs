// <copyright file="GetReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="GetReconciliationQuery"/>: computed from the current inputs, so it also works before a run.</summary>
/// <param name="views">The perimeters.</param>
/// <param name="validation">The inputs.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetReconciliationQueryHandler(PerimeterViews views, GroupValidationService validation, IMapper mapper)
    : IRequestHandler<GetReconciliationQuery, ReconciliationDto>
{
    /// <inheritdoc/>
    public Task<ReconciliationDto> Handle(GetReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReconciliationDto> HandleCoreAsync(GetReconciliationQuery request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var (_, input) = await validation.CheckAsync(perimeter, cancellationToken).ConfigureAwait(false);
        if (input.Nodes.FirstOrDefault(n => !input.Rates.ContainsKey(n.Id)) is { } missing)
        {
            throw GroupConsolidationErrors.RatesIncomplete(missing.Currency);
        }

        var pairs = GroupReciprocalEliminator.Eliminate(input, GroupConsolidationEngine.Translate(input)).Pairs;
        int Count(string status) => pairs.Count(p => string.Equals(p.Status, status, StringComparison.Ordinal));
        var summary = new ReconciliationSummaryDto(pairs.Count, Count("matched"), Count("within_tolerance"), Count("in_transit"), Count("variance"), GroupMath.Text(pairs.Sum(p => p.Residual)));
        return new ReconciliationDto(mapper.Map<IReadOnlyList<ReconciliationPairDto>>(pairs), summary);
    }
}
