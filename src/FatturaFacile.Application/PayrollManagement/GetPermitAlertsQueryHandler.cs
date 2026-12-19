// <copyright file="GetPermitAlertsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetPermitAlertsQuery"/>.</summary>
/// <param name="audit">The permit audit.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPermitAlertsQueryHandler(PermitAudit audit, IDateTimeProvider clock) : IRequestHandler<GetPermitAlertsQuery, PermitAlertsDto>
{
    /// <inheritdoc/>
    public Task<PermitAlertsDto> Handle(GetPermitAlertsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var asOf = request.AsOf ?? DateOnly.FromDateTime(clock.UtcNow);
        return audit.AuditAsync(asOf, request.WarningDays ?? PermitAudit.DefaultWarningDays, cancellationToken);
    }
}
