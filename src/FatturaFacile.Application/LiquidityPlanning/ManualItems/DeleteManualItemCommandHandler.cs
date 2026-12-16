// <copyright file="DeleteManualItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.ManualItems;

/// <summary>Handles <see cref="DeleteManualItemCommand"/>.</summary>
/// <param name="items">The items.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteManualItemCommandHandler(IRepository<ForecastManualItem> items, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteManualItemCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteManualItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteManualItemCommand request, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LiquidityPlanningErrors.ManualItemNotFound();
        items.Remove(item);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
