// <copyright file="CreateMarketRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.MarketRates;

/// <summary>Handles <see cref="CreateMarketRateCommand"/>.</summary>
/// <param name="store">The rate store.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateMarketRateCommandHandler(FxMarketRateStore store, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateMarketRateCommand, MarketRateDto>
{
    /// <inheritdoc/>
    public Task<MarketRateDto> Handle(CreateMarketRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MarketRateDto> HandleCoreAsync(CreateMarketRateCommand request, CancellationToken cancellationToken)
    {
        var input = new FxRateInput(
            request.RateDate.Value!.Value,
            request.BaseCurrency.Value!,
            request.QuoteCurrency.Value!,
            request.Rate.Value!.Value,
            request.TenorDays.Value ?? 0,
            request.SwapPoints.Value,
            FxRateSources.Manual);
        var row = await store.StoreAsync(input, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MarketRateDto>(row);
    }
}
