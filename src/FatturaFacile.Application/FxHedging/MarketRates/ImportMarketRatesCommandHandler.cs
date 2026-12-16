// <copyright file="ImportMarketRatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.MarketRates;

/// <summary>Handles <see cref="ImportMarketRatesCommand"/>: the ECB quotes foreign currencies per EUR, the SNB CHF per foreign currency.</summary>
/// <param name="store">The rate store.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ImportMarketRatesCommandHandler(FxMarketRateStore store, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<ImportMarketRatesCommand, IReadOnlyList<MarketRateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<MarketRateDto>> Handle(ImportMarketRatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<MarketRateDto>> HandleCoreAsync(ImportMarketRatesCommand request, CancellationToken cancellationToken)
    {
        var source = request.Source.Value!;
        if (!FxRateSources.Importable.Contains(source, StringComparer.Ordinal))
        {
            throw FxHedgingErrors.RateSourceNotImportable();
        }

        var ecb = string.Equals(source, FxRateSources.Ecb, StringComparison.Ordinal);
        var date = request.RateDate.Value!.Value;
        var stored = new List<FxMarketRate>();
        foreach (var (key, value) in request.Quotes.Value!)
        {
            var currency = key.ToUpperInvariant();
            var (baseCurrency, quoteCurrency) = ecb ? ("EUR", currency) : (currency, "CHF");
            if (string.Equals(baseCurrency, quoteCurrency, StringComparison.Ordinal))
            {
                continue;
            }

            var input = new FxRateInput(date, baseCurrency, quoteCurrency, value, TenorDays: 0, SwapPoints: null, source);
            stored.Add(await store.StoreAsync(input, cancellationToken).ConfigureAwait(false));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. stored.Select(mapper.Map<MarketRateDto>)];
    }
}
