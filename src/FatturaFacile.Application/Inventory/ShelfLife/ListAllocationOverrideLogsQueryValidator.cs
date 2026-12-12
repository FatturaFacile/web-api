// <copyright file="ListAllocationOverrideLogsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Validates <see cref="ListAllocationOverrideLogsQuery"/>: the period is in order, the item exists and the codes are known.
/// </summary>
public sealed class ListAllocationOverrideLogsQueryValidator : AbstractValidator<ListAllocationOverrideLogsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListAllocationOverrideLogsQueryValidator"/> class.
    /// </summary>
    /// <param name="items">The items.</param>
    public ListAllocationOverrideLogsQueryValidator(IRepository<StockItem> items)
    {
        _ = RuleFor(q => q.To.Value)
            .Must((query, to) => to is null || query.From.Value is null || to >= query.From.Value)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
        this.Exists(q => q.StockItemId.Value, "stock_item_id", items);
        this.OneOf(q => q.OverrideReasonCode.Value, "override_reason_code", AllocationOverrideLog.ReasonCodes);
        this.OneOf(q => q.ViolationType.Value, "violation_type", AllocationOverrideLog.ViolationTypes);
    }
}
