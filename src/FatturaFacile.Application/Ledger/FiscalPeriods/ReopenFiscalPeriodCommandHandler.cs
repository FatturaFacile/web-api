// <copyright file="ReopenFiscalPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Handles <see cref="ReopenFiscalPeriodCommand"/>.
/// </summary>
/// <param name="closing">The period closing service.</param>
public sealed class ReopenFiscalPeriodCommandHandler(PeriodClosingService closing) : IRequestHandler<ReopenFiscalPeriodCommand, FiscalPeriodDto>
{
    /// <inheritdoc/>
    public Task<FiscalPeriodDto> Handle(ReopenFiscalPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalPeriodDto> HandleCoreAsync(ReopenFiscalPeriodCommand command, CancellationToken cancellationToken) =>
        FiscalPeriodDto.From(await closing.ReopenPeriodAsync(command.Id, cancellationToken).ConfigureAwait(false));
}
