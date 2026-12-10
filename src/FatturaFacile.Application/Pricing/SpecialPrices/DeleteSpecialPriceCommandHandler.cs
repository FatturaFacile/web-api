// <copyright file="DeleteSpecialPriceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.History;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.SpecialPrices;

/// <summary>
/// Handles <see cref="DeleteSpecialPriceCommand"/>: the special price is soft-deleted and the price history gets a "deleted"
/// row.
/// </summary>
/// <param name="prices">The special prices.</param>
/// <param name="history">The price history recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSpecialPriceCommandHandler(
    IRepository<CustomerSpecialPrice> prices,
    PriceHistoryRecorder history,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteSpecialPriceCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteSpecialPriceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteSpecialPriceCommand command, CancellationToken cancellationToken)
    {
        var price = await prices.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw PricingErrors.SpecialPrice();
        await history.SpecialDeletedAsync(price, cancellationToken).ConfigureAwait(false);
        prices.Remove(price);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
