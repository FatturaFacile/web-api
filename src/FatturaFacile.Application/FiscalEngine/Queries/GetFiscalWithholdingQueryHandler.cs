// <copyright file="GetFiscalWithholdingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FiscalEngine.Engines;
using MediatR;

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// Computes the withholding with the rule valid on the date.
/// </summary>
/// <param name="engines">The engines.</param>
/// <param name="clock">The clock.</param>
public sealed class GetFiscalWithholdingQueryHandler(FiscalEngineRegistry engines, IDateTimeProvider clock)
    : IRequestHandler<GetFiscalWithholdingQuery, FiscalWithholdingDto>
{
    private const string SwissCode = "verrechnungssteuer";
    private const string DefaultCode = "ritenuta_professionisti";

    /// <inheritdoc/>
    public Task<FiscalWithholdingDto> Handle(GetFiscalWithholdingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalWithholdingDto> HandleCoreAsync(GetFiscalWithholdingQuery request, CancellationToken cancellationToken)
    {
        var on = FiscalEngineQueryValues.On(request, clock);
        var country = request.Country.ToUpperInvariant();
        var fallback = string.Equals(country, "CH", StringComparison.Ordinal) ? SwissCode : DefaultCode;
        var code = string.IsNullOrEmpty(request.Code) ? fallback : request.Code;
        var (rate, gross, withheld, net) = await engines.WithholdingAsync(country, FiscalEngineQueryValues.Amount(request), code, on, cancellationToken).ConfigureAwait(false);
        return new FiscalWithholdingDto(code, FiscalAmounts.Format(rate), FiscalAmounts.Format(gross), FiscalAmounts.Format(withheld), FiscalAmounts.Format(net), country, on);
    }
}
