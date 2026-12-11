// <copyright file="UpdateShelfLifeRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Changes a shelf-life rule (the legacy "CustomerShelfLifeRuleController::update"); a field that is not sent stays as it is.
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record UpdateShelfLifeRuleCommand(Guid Id) : ICommand<CustomerShelfLifeRuleDto>, ITransactionalRequest, IShelfLifeRuleFields
{
    /// <summary>
    /// Gets the customer the rule applies to (required without a sales channel).
    /// </summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>
    /// Gets the sales channel the rule applies to (GDO, PHARMA, HORECA, B2B or RETAIL; required without a customer).
    /// </summary>
    public Optional<string?> SalesChannel { get; init; }

    /// <summary>
    /// Gets the item the rule is narrowed to.
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the item category the rule is narrowed to.
    /// </summary>
    public Optional<Guid?> StockItemCategoryId { get; init; }

    /// <summary>
    /// Gets the minimum residual days (0 to 36500; required without a residual percent).
    /// </summary>
    public Optional<int?> MinResidualDays { get; init; }

    /// <summary>
    /// Gets the minimum residual percent (0 to 100; required without residual days).
    /// </summary>
    public Optional<decimal?> MinResidualPercent { get; init; }

    /// <summary>
    /// Gets the enforcement mode ("hard_block" or "warn_with_override").
    /// </summary>
    public Optional<string?> EnforcementMode { get; init; }

    /// <summary>
    /// Gets the reference date ("order_date", "shipment_date" or "delivery_date").
    /// </summary>
    public Optional<string?> ReferenceDateType { get; init; }

    /// <summary>
    /// Gets the priority (-1000 to 1000).
    /// </summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>
    /// Gets a value indicating whether the rule is active.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
