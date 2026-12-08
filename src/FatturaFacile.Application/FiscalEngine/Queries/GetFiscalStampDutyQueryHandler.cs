// <copyright file="GetFiscalStampDutyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FiscalEngine.Engines;
using MediatR;

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// Asks the engine of the country whether the stamp duty is due.
/// </summary>
/// <param name="engines">The engines.</param>
/// <param name="clock">The clock.</param>
public sealed class GetFiscalStampDutyQueryHandler(FiscalEngineRegistry engines, IDateTimeProvider clock)
    : IRequestHandler<GetFiscalStampDutyQuery, FiscalStampDutyDto>
{
    /// <inheritdoc/>
    public Task<FiscalStampDutyDto> Handle(GetFiscalStampDutyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalStampDutyDto> HandleCoreAsync(GetFiscalStampDutyQuery request, CancellationToken cancellationToken)
    {
        var on = FiscalEngineQueryValues.On(request, clock);
        var engine = engines.For(request.Country);
        var (due, amount, threshold) = await engine.StampDutyAsync(FiscalEngineQueryValues.Amount(request), on, cancellationToken).ConfigureAwait(false);
        return new FiscalStampDutyDto(due, FiscalAmounts.Format(amount), threshold, engine.Country, on);
    }
}
