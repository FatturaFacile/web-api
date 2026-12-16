// <copyright file="DeleteMarketRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.MarketRates;

/// <summary>Handles <see cref="DeleteMarketRateCommand"/>.</summary>
/// <param name="rates">The market rates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteMarketRateCommandHandler(IRepository<FxMarketRate> rates, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteMarketRateCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteMarketRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteMarketRateCommand request, CancellationToken cancellationToken)
    {
        var rate = await rates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (rate is null || rate.TenantId is null)
        {
            throw FxHedgingErrors.RateNotFound();
        }

        rates.Remove(rate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
