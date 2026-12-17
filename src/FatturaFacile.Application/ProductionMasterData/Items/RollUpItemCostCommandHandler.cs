// <copyright file="RollUpItemCostCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Rolls up the cost of an item.</summary>
/// <param name="items">The items.</param>
/// <param name="rollup">The rollup.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RollUpItemCostCommandHandler(IRepository<ManufacturingItem> items, ItemCostRollup rollup, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<RollUpItemCostCommand, ItemCostDto>
{
    /// <inheritdoc/>
    public Task<ItemCostDto> Handle(RollUpItemCostCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItemCostDto> HandleCoreAsync(RollUpItemCostCommand request, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var date = string.IsNullOrEmpty(request.Date)
            ? DateOnly.FromDateTime(clock.UtcNow)
            : DateOnly.ParseExact(request.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var result = await rollup.RollUpAsync(item, date, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
