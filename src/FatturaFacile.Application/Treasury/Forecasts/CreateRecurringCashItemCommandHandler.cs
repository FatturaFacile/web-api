// <copyright file="CreateRecurringCashItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Handles <see cref="CreateRecurringCashItemCommand"/>.
/// </summary>
/// <param name="items">The recurring items.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRecurringCashItemCommandHandler(IRepository<RecurringCashItem> items, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateRecurringCashItemCommand, RecurringCashItemDto>
{
    /// <inheritdoc/>
    public Task<RecurringCashItemDto> Handle(CreateRecurringCashItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecurringCashItemDto> HandleCoreAsync(CreateRecurringCashItemCommand command, CancellationToken cancellationToken)
    {
        var amount = Math.Round(command.Amount.Value!.Value, 2, MidpointRounding.AwayFromZero);
        var item = new RecurringCashItem(
            command.Name.Value!,
            command.Category.Value,
            command.Direction.Value!,
            amount,
            command.Currency.Value!,
            command.Frequency.Value!,
            command.NextDate.Value!.Value,
            command.EndDate.Value);
        await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ForecastPresenter.Present(item);
    }
}
