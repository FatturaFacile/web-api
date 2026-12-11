// <copyright file="LotGraphNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// A node of a genealogy graph: a lot, a supplier, a production order, a stock position or a serial number.
/// </summary>
public sealed record LotGraphNodeDto
{
    /// <summary>
    /// The direction of the root node.
    /// </summary>
    public const string RootDirection = "root";

    /// <summary>
    /// Gets the identifier of the node, prefixed by its kind ("lot:", "supplier:", "mo:", "stock:", "serial:").
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Gets the record behind the node.
    /// </summary>
    public required string EntityId { get; init; }

    /// <summary>
    /// Gets the kind: "raw_lot", "intermediate_lot", "finished_lot", "supplier", "production_order", "warehouse_stock" or "serial".
    /// </summary>
    public required string NodeType { get; init; }

    /// <summary>
    /// Gets the direction: "root", "upstream" or "downstream".
    /// </summary>
    public required string Direction { get; init; }

    /// <summary>
    /// Gets the level relative to the root: negative upstream, positive downstream.
    /// </summary>
    public required int Level { get; init; }

    /// <summary>
    /// Gets the label.
    /// </summary>
    public required string Label { get; init; }

    /// <summary>
    /// Gets the second line of the label.
    /// </summary>
    public string? Sublabel { get; init; }

    /// <summary>
    /// Gets the SKU.
    /// </summary>
    public string? Sku { get; init; }

    /// <summary>
    /// Gets the item name.
    /// </summary>
    public string? ItemName { get; init; }

    /// <summary>
    /// Gets the lot number.
    /// </summary>
    public string? LotNumber { get; init; }

    /// <summary>
    /// Gets the serial number.
    /// </summary>
    public string? SerialNumber { get; init; }

    /// <summary>
    /// Gets the compliance status.
    /// </summary>
    public string ComplianceStatus { get; init; } = "released";

    /// <summary>
    /// Gets a value indicating whether the node is quarantined.
    /// </summary>
    public bool IsQuarantined { get; init; }

    /// <summary>
    /// Gets the reason the node is blocked.
    /// </summary>
    public string? BlockReason { get; init; }

    /// <summary>
    /// Gets the quantity.
    /// </summary>
    public decimal? Quantity { get; init; }

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public string? Uom { get; init; }

    /// <summary>
    /// Gets the date that places the node in time.
    /// </summary>
    public DateOnly? Date { get; init; }

    /// <summary>
    /// Gets the expiration date.
    /// </summary>
    public DateOnly? ExpirationDate { get; init; }

    /// <summary>
    /// Gets the certificate of analysis reference.
    /// </summary>
    public string? CoaReference { get; init; }

    /// <summary>
    /// Gets a value indicating whether a certificate of analysis document is stored.
    /// </summary>
    public bool? HasCoa { get; init; }

    /// <summary>
    /// Gets the document number.
    /// </summary>
    public string? DocumentNumber { get; init; }

    /// <summary>
    /// Gets the lifecycle status of a serial number.
    /// </summary>
    public string? LifecycleStatus { get; init; }

    /// <summary>
    /// Merges a second sighting of the same node into this one: the values that the new one knows win, and the root keeps its
    /// direction and level.
    /// </summary>
    /// <param name="other">The new sighting.</param>
    /// <returns>The merged node.</returns>
    public LotGraphNodeDto MergeWith(LotGraphNodeDto other)
    {
        ArgumentNullException.ThrowIfNull(other);
        var root = string.Equals(Direction, RootDirection, StringComparison.Ordinal);
        return other with
        {
            Direction = root ? RootDirection : other.Direction,
            Level = root ? 0 : other.Level,
            Sublabel = other.Sublabel ?? Sublabel,
            Sku = other.Sku ?? Sku,
            ItemName = other.ItemName ?? ItemName,
            LotNumber = other.LotNumber ?? LotNumber,
            SerialNumber = other.SerialNumber ?? SerialNumber,
            BlockReason = other.BlockReason ?? BlockReason,
            Quantity = other.Quantity ?? Quantity,
            Uom = other.Uom ?? Uom,
            Date = other.Date ?? Date,
            ExpirationDate = other.ExpirationDate ?? ExpirationDate,
            CoaReference = other.CoaReference ?? CoaReference,
            HasCoa = other.HasCoa ?? HasCoa,
            DocumentNumber = other.DocumentNumber ?? DocumentNumber,
            LifecycleStatus = other.LifecycleStatus ?? LifecycleStatus,
        };
    }
}
