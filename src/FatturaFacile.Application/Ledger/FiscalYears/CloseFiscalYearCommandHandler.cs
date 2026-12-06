// <copyright file="CloseFiscalYearCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Handles <see cref="CloseFiscalYearCommand"/>.
/// </summary>
/// <param name="closing">The period closing service.</param>
public sealed class CloseFiscalYearCommandHandler(PeriodClosingService closing) : IRequestHandler<CloseFiscalYearCommand, FinancialClosingRunDto>
{
    /// <inheritdoc/>
    public Task<FinancialClosingRunDto> Handle(CloseFiscalYearCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FinancialClosingRunDto> HandleCoreAsync(CloseFiscalYearCommand command, CancellationToken cancellationToken) =>
        FinancialClosingRunDto.From(await closing.CloseFiscalYearAsync(command.Id, cancellationToken).ConfigureAwait(false));
}
