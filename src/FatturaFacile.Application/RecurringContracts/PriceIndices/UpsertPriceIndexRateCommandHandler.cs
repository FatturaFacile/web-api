// <copyright file="UpsertPriceIndexRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.PriceIndices;

/// <summary>
/// Handles <see cref="UpsertPriceIndexRateCommand"/>: the rate of the index and the month is updated, or created when there
/// is none (Laravel "updateOrCreate").
/// </summary>
/// <param name="rates">The rates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpsertPriceIndexRateCommandHandler(
    IRepository<PriceIndexRate> rates,
    IUnitOfWork unitOfWork) : IRequestHandler<UpsertPriceIndexRateCommand, PriceIndexRateDto>
{
    /// <inheritdoc/>
    public Task<PriceIndexRateDto> Handle(UpsertPriceIndexRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PriceIndexRateDto> HandleCoreAsync(UpsertPriceIndexRateCommand command, CancellationToken cancellationToken)
    {
        var type = command.IndexType.Value!;
        var period = command.Period.Value!;
        var rate = (await rates.ListAsync(r => r.IndexType == type && r.Period == period, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (rate is null)
        {
            rate = new PriceIndexRate(type, period, command.IndexValue.Value!.Value);
            await rates.AddAsync(rate, cancellationToken).ConfigureAwait(false);
        }

        rate.Revise(command.IndexValue.Value!.Value, command.PublishedAt.Value, command.SourceReference.Value);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PriceIndexRatePresenter.Present(rate);
    }
}
