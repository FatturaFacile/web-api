// <copyright file="GetReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="GetReconciliationQuery"/>.</summary>
/// <param name="access">The trip access.</param>
/// <param name="reconciliation">The reconciliation service.</param>
public sealed class GetReconciliationQueryHandler(TravelTripAccess access, TravelReconciliationService reconciliation)
    : IRequestHandler<GetReconciliationQuery, TravelReconciliationDto>
{
    /// <inheritdoc/>
    public Task<TravelReconciliationDto> Handle(GetReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelReconciliationDto> HandleCoreAsync(GetReconciliationQuery request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireAsync(request.TripId, cancellationToken).ConfigureAwait(false);
        return await reconciliation.SummarizeAsync(trip, cancellationToken).ConfigureAwait(false);
    }
}
