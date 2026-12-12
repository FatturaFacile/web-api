// <copyright file="DeleteRecurringCashItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Handles <see cref="DeleteRecurringCashItemCommand"/>.
/// </summary>
/// <param name="items">The recurring items.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRecurringCashItemCommandHandler(IRepository<RecurringCashItem> items, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRecurringCashItemCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRecurringCashItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteRecurringCashItemCommand command, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(command.ItemId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.RecurringItemNotFound();
        items.Remove(item);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
