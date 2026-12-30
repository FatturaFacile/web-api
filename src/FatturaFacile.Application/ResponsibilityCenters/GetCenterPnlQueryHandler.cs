// <copyright file="GetCenterPnlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Handles <see cref="GetCenterPnlQuery"/>.</summary>
/// <param name="ledger">The profit and loss reader.</param>
public sealed class GetCenterPnlQueryHandler(ResponsibilityLedger ledger)
    : IRequestHandler<GetCenterPnlQuery, CenterPnlDto>
{
    /// <inheritdoc/>
    public Task<CenterPnlDto> Handle(GetCenterPnlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ledger.PnlAsync(request.Id, request.From, request.To, cancellationToken);
    }
}
