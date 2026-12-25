// <copyright file="GetPnlOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Handles <see cref="GetPnlOverviewQuery"/>.</summary>
/// <param name="ledger">The profit and loss reader.</param>
public sealed class GetPnlOverviewQueryHandler(ResponsibilityLedger ledger)
    : IRequestHandler<GetPnlOverviewQuery, IReadOnlyList<CenterScorecardDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CenterScorecardDto>> Handle(GetPnlOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ledger.OverviewAsync(request.From, request.To, cancellationToken);
    }
}
