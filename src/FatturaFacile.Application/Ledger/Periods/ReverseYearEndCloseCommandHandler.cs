// <copyright file="ReverseYearEndCloseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Handles <see cref="ReverseYearEndCloseCommand"/>.
/// </summary>
/// <param name="closing">The period closing service.</param>
/// <param name="periods">The fiscal period repository.</param>
public sealed class ReverseYearEndCloseCommandHandler(PeriodClosingService closing, IRepository<FiscalPeriod> periods)
    : IRequestHandler<ReverseYearEndCloseCommand, FiscalYearDto>
{
    /// <inheritdoc/>
    public Task<FiscalYearDto> Handle(ReverseYearEndCloseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalYearDto> HandleCoreAsync(ReverseYearEndCloseCommand command, CancellationToken cancellationToken)
    {
        var year = await closing.ReopenFiscalYearAsync(command.Id, command.Reason ?? string.Empty, cancellationToken).ConfigureAwait(false);
        var yearId = year.Id;
        return FiscalYearDto.From(year, await periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false));
    }
}
