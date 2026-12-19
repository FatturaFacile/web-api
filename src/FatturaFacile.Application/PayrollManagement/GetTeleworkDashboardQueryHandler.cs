// <copyright file="GetTeleworkDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetTeleworkDashboardQuery"/>.</summary>
/// <param name="telework">The teleworking ledger.</param>
/// <param name="clock">The clock.</param>
public sealed class GetTeleworkDashboardQueryHandler(FrontierTelework telework, IDateTimeProvider clock)
    : IRequestHandler<GetTeleworkDashboardQuery, FrontierDashboardDto>
{
    /// <inheritdoc/>
    public Task<FrontierDashboardDto> Handle(GetTeleworkDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return telework.DashboardAsync(request.Filter.Year ?? clock.UtcNow.Year, cancellationToken);
    }
}
