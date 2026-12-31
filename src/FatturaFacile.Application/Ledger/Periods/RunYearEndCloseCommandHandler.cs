// <copyright file="RunYearEndCloseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using MediatR;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Handles <see cref="RunYearEndCloseCommand"/>.
/// </summary>
/// <param name="closing">The period closing service.</param>
public sealed class RunYearEndCloseCommandHandler(PeriodClosingService closing) : IRequestHandler<RunYearEndCloseCommand, FinancialClosingRunDto>
{
    /// <inheritdoc/>
    public Task<FinancialClosingRunDto> Handle(RunYearEndCloseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FinancialClosingRunDto> HandleCoreAsync(RunYearEndCloseCommand command, CancellationToken cancellationToken) =>
        FinancialClosingRunDto.From(await closing.RunYearEndCloseAsync(command.Id, cancellationToken).ConfigureAwait(false));
}
