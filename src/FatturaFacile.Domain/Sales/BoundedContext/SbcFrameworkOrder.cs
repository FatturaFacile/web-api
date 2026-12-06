// <copyright file="SbcFrameworkOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

#pragma warning disable RCS1085 // The backing fields are assigned by the domain methods while the properties stay init-only.

/// <summary>
/// A framework or sales order of the sales bounded context (table "sbc_framework_orders").
/// </summary>
public sealed class SbcFrameworkOrder : BaseEnterpriseEntity, ITenantEntity
{

    private decimal _releasedAmount;
    private decimal _remainingCeiling;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the framework order identifier.
    /// </summary>
    public Guid? FrameworkOrderId { get; init; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Guid? DossierId { get; init; }

    /// <summary>
    /// Gets the quote identifier.
    /// </summary>
    public Guid? QuoteId { get; init; }

    /// <summary>
    /// Gets the order number.
    /// </summary>
    public string OrderNumber { get; init; } = string.Empty;

    /// <summary>
    /// Gets the order kind.
    /// </summary>
    public string OrderKind { get; init; } = string.Empty;

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the ceiling amount.
    /// </summary>
    public decimal CeilingAmount { get; init; }

    /// <summary>
    /// Gets the released amount.
    /// </summary>
    public decimal ReleasedAmount
    {
        get => _releasedAmount;
        init => _releasedAmount = value;
    }

    /// <summary>
    /// Gets the remaining ceiling.
    /// </summary>
    public decimal RemainingCeiling
    {
        get => _remainingCeiling;
        init => _remainingCeiling = value;
    }

    /// <summary>
    /// Gets the valid from.
    /// </summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>
    /// Gets the valid to.
    /// </summary>
    public DateOnly? ValidTo { get; init; }

    /// <summary>
    /// Gets the ATP quantity.
    /// </summary>
    public decimal AtpQty { get; init; }

    /// <summary>
    /// Gets the CTP quantity.
    /// </summary>
    public decimal CtpQty { get; init; }

    /// <summary>
    /// Gets the requested quantity.
    /// </summary>
    public decimal RequestedQty { get; init; }

    /// <summary>
    /// Gets the reserved stock quantity.
    /// </summary>
    public decimal ReservedStockQty { get; init; }

    /// <summary>
    /// Gets the shipped quantity.
    /// </summary>
    public decimal ShippedQty { get; init; }

    /// <summary>
    /// Gets the backorder quantity.
    /// </summary>
    public decimal BackorderQty { get; init; }

    /// <summary>
    /// Gets the total amount.
    /// </summary>
    public decimal TotalAmount { get; init; }

    /// <summary>
    /// Gets the fulfillment status.
    /// </summary>
    public string FulfillmentStatus { get; init; } = string.Empty;

    /// <summary>
    /// Gets the lines.
    /// </summary>
    public string? Lines { get; init; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Registers a call-off against the ceiling of a framework agreement.
    /// </summary>
    /// <param name="amount">The call-off amount.</param>
    public void RegisterCallOff(decimal amount)
    {
        _releasedAmount = Math.Round(_releasedAmount + amount, 2, MidpointRounding.AwayFromZero);
        _remainingCeiling = Math.Round(_remainingCeiling - amount, 2, MidpointRounding.AwayFromZero);
    }
}
