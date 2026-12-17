// <copyright file="NonconformityFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>The fields of a non-conformity form.</summary>
public abstract record NonconformityFields
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the severity.</summary>
    public Optional<string?> Severity { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<string?> Priority { get; init; }

    /// <summary>Gets the department.</summary>
    public Optional<string?> Department { get; init; }

    /// <summary>Gets the due date.</summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>Gets the owner.</summary>
    public Optional<Guid?> OwnerId { get; init; }

    /// <summary>Gets the business partner.</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the stock lot.</summary>
    public Optional<Guid?> StockLotId { get; init; }

    /// <summary>Gets the lot number.</summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>Gets the purchase order.</summary>
    public Optional<Guid?> PurchaseOrderId { get; init; }

    /// <summary>Gets the sales order.</summary>
    public Optional<Guid?> SalesOrderId { get; init; }

    /// <summary>Gets the production order.</summary>
    public Optional<Guid?> ProductionOrderId { get; init; }

    /// <summary>Gets the inspection plan.</summary>
    public Optional<Guid?> InspectionPlanId { get; init; }

    /// <summary>Gets the immediate action.</summary>
    public Optional<string?> ContainmentAction { get; init; }

    /// <summary>Gets the containment type.</summary>
    public Optional<string?> ContainmentType { get; init; }

    /// <summary>Gets the affected quantity.</summary>
    public Optional<decimal?> AffectedQuantity { get; init; }

    /// <summary>Gets the blocked quantity.</summary>
    public Optional<decimal?> BlockedQuantity { get; init; }

    /// <summary>Gets the cost of non-quality.</summary>
    public Optional<decimal?> NonQualityCost { get; init; }

    /// <summary>Gets the currency of the cost.</summary>
    public Optional<string?> CostCurrency { get; init; }
}
