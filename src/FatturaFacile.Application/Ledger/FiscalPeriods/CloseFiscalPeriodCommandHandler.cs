// <copyright file="CloseFiscalPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Handles <see cref="CloseFiscalPeriodCommand"/> and offers the closing to the Academy.
/// </summary>
/// <param name="closing">The period closing service.</param>
/// <param name="academy">The Academy ERP event publisher.</param>
public sealed class CloseFiscalPeriodCommandHandler(PeriodClosingService closing, IAcademyErpEventPublisher academy) : IRequestHandler<CloseFiscalPeriodCommand, FiscalPeriodDto>
{
    /// <inheritdoc/>
    public Task<FiscalPeriodDto> Handle(CloseFiscalPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalPeriodDto> HandleCoreAsync(CloseFiscalPeriodCommand command, CancellationToken cancellationToken)
    {
        var period = FiscalPeriodDto.From(await closing.ClosePeriodAsync(command.Id, cancellationToken).ConfigureAwait(false));
        await academy.PublishAsync(
            AcademyErpEvents.PeriodClosed,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["fiscal_period_id"] = period.Id },
            cancellationToken).ConfigureAwait(false);
        return period;
    }
}
