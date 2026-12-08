// <copyright file="GetFiscalVatRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FiscalEngine.Engines;
using MediatR;

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// Asks the engine of the country for its rates.
/// </summary>
/// <param name="engines">The engines.</param>
/// <param name="clock">The clock.</param>
public sealed class GetFiscalVatRatesQueryHandler(FiscalEngineRegistry engines, IDateTimeProvider clock)
    : IRequestHandler<GetFiscalVatRatesQuery, FiscalVatRatesDto>
{
    /// <inheritdoc/>
    public Task<FiscalVatRatesDto> Handle(GetFiscalVatRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalVatRatesDto> HandleCoreAsync(GetFiscalVatRatesQuery request, CancellationToken cancellationToken)
    {
        var on = FiscalEngineQueryValues.On(request, clock);
        var engine = engines.For(request.Country);
        return new FiscalVatRatesDto(engine.Country, on, await engine.VatRatesAsync(on, cancellationToken).ConfigureAwait(false));
    }
}
