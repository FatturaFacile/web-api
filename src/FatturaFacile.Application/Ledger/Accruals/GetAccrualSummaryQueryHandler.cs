// <copyright file="GetAccrualSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Handles <see cref="GetAccrualSummaryQuery"/>.
/// </summary>
/// <param name="schedule">The schedule service.</param>
public sealed class GetAccrualSummaryQueryHandler(AccrualScheduleService schedule) : IRequestHandler<GetAccrualSummaryQuery, AccrualSummaryDto>
{
    /// <inheritdoc/>
    public Task<AccrualSummaryDto> Handle(GetAccrualSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return schedule.SummaryAsync(request, cancellationToken);
    }
}
