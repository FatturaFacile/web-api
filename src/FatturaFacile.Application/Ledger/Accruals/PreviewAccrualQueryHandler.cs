// <copyright file="PreviewAccrualQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Handles <see cref="PreviewAccrualQuery"/>.
/// </summary>
/// <param name="schedule">The schedule service.</param>
public sealed class PreviewAccrualQueryHandler(AccrualScheduleService schedule) : IRequestHandler<PreviewAccrualQuery, AccrualCalculation>
{
    /// <inheritdoc/>
    public Task<AccrualCalculation> Handle(PreviewAccrualQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AccrualCalculation> HandleCoreAsync(PreviewAccrualQuery request, CancellationToken cancellationToken)
    {
        var window = await schedule.ResolveFiscalWindowAsync(request.FiscalYearId, request.Year, cancellationToken).ConfigureAwait(false);
        var fyStart = window.Start;
        var fyEnd = request.CutoffDate ?? window.End;
        if (fyEnd < fyStart)
        {
            fyStart = new DateOnly(fyEnd.Year, 1, 1);
        }

        return AccrualCalculator.Calculate(
            request.TotalAmount!.Value,
            request.CompetenceStartDate!.Value,
            request.CompetenceEndDate!.Value,
            fyStart,
            fyEnd,
            request.DocumentDate,
            request.Direction,
            request.AccrualType);
    }
}
