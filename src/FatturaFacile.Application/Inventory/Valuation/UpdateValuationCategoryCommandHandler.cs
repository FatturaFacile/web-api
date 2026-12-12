// <copyright file="UpdateValuationCategoryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Handles <see cref="UpdateValuationCategoryCommand"/> (the legacy "ChangeValuationMethodAction::updateCategory"): only an owner or admin
/// of the tenant may change it (the legacy gate "inventory.valuation.manage").
/// </summary>
/// <param name="categories">The stock item categories.</param>
/// <param name="access">The manager check.</param>
public sealed class UpdateValuationCategoryCommandHandler(IRepository<StockItemCategory> categories, InventoryManagerAccess access)
    : IRequestHandler<UpdateValuationCategoryCommand, ValuationCategoryDto>
{
    /// <inheritdoc/>
    public Task<ValuationCategoryDto> Handle(UpdateValuationCategoryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static T Pick<T>(Optional<T> sent, T current) => sent.HasValue ? sent.Value : current;

    private async Task<ValuationCategoryDto> HandleCoreAsync(UpdateValuationCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItemCategory), command.Id);
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        category.SetValuationMethod(ValuationMethods.Normalize(command.ValuationMethod.Value) ?? ValuationMethods.WeightedAverage);
        category.SetAccounts(
            Pick(command.InventoryAccountId, category.InventoryAccountId),
            Pick(command.CogsAccountId, category.CogsAccountId),
            Pick(command.PpvAccountId, category.PpvAccountId),
            Pick(command.LandedCostClearingAccountId, category.LandedCostClearingAccountId));
        categories.Update(category);
        return new ValuationCategoryDto(
            category.Id,
            category.Code,
            category.Name,
            category.ValuationMethod,
            category.InventoryAccountId,
            category.CogsAccountId,
            category.PpvAccountId,
            category.LandedCostClearingAccountId,
            category.UpdatedAt);
    }
}
