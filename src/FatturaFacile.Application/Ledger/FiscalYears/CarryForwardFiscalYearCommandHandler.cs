// <copyright file="CarryForwardFiscalYearCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Handles <see cref="CarryForwardFiscalYearCommand"/>.
/// </summary>
/// <param name="closing">The period closing service.</param>
public sealed class CarryForwardFiscalYearCommandHandler(PeriodClosingService closing) : IRequestHandler<CarryForwardFiscalYearCommand, CarryForwardDto>
{
    /// <inheritdoc/>
    public Task<CarryForwardDto> Handle(CarryForwardFiscalYearCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CarryForwardDto> HandleCoreAsync(CarryForwardFiscalYearCommand command, CancellationToken cancellationToken)
    {
        var entry = await closing.CarryForwardAsync(command.Id, cancellationToken).ConfigureAwait(false);
        return new CarryForwardDto(entry?.Id, entry?.EntryNumber);
    }
}
