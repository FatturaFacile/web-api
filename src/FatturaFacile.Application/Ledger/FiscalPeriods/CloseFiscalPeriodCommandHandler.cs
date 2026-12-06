// <copyright file="CloseFiscalPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Handles <see cref="CloseFiscalPeriodCommand"/>.
/// </summary>
/// <param name="closing">The period closing service.</param>
public sealed class CloseFiscalPeriodCommandHandler(PeriodClosingService closing) : IRequestHandler<CloseFiscalPeriodCommand, FiscalPeriodDto>
{
    /// <inheritdoc/>
    public Task<FiscalPeriodDto> Handle(CloseFiscalPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalPeriodDto> HandleCoreAsync(CloseFiscalPeriodCommand command, CancellationToken cancellationToken) =>
        FiscalPeriodDto.From(await closing.ClosePeriodAsync(command.Id, cancellationToken).ConfigureAwait(false));
}
