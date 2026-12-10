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
        var value = command.IndexValue.Value!.Value;
        var rate = (await rates.ListAsync(r => r.IndexType == type && r.Period == period, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var exists = rate is not null;
        rate ??= new PriceIndexRate(type, period, value);
        rate.Revise(value, command.PublishedAt.Value, command.SourceReference.Value);
        if (exists)
        {
            // ListAsync returns untracked rows: the revision of an existing rate is persisted only by an explicit update.
            rates.Update(rate);
        }
        else
        {
            await rates.AddAsync(rate, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PriceIndexRatePresenter.Present(rate);
    }
}
