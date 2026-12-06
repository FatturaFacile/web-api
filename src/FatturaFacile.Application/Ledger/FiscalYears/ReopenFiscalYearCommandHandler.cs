// <copyright file="ReopenFiscalYearCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Handles <see cref="ReopenFiscalYearCommand"/>.
/// </summary>
/// <param name="closing">The period closing service.</param>
/// <param name="periods">The fiscal period repository.</param>
public sealed class ReopenFiscalYearCommandHandler(PeriodClosingService closing, IRepository<FiscalPeriod> periods)
    : IRequestHandler<ReopenFiscalYearCommand, FiscalYearDto>
{
    /// <inheritdoc/>
    public Task<FiscalYearDto> Handle(ReopenFiscalYearCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalYearDto> HandleCoreAsync(ReopenFiscalYearCommand command, CancellationToken cancellationToken)
    {
        var year = await closing.ReopenFiscalYearAsync(command.Id, command.Reason.Value ?? string.Empty, cancellationToken).ConfigureAwait(false);
        var yearId = year.Id;
        return FiscalYearDto.From(year, await periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false));
    }
}
