// <copyright file="ScanFlowData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// The data of a step: what was scanned and the context of the flow.
/// </summary>
public sealed record ScanFlowData
{
    /// <summary>Gets the scanned text.</summary>
    public string? Scan { get; init; }

    /// <summary>Gets the step.</summary>
    public string? Step { get; init; }

    /// <summary>Gets the device.</summary>
    public string? DeviceUid { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the typed quantity.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the purchase order.</summary>
    public Guid? PurchaseOrderId { get; init; }

    /// <summary>Gets the pick line.</summary>
    public Guid? PickLineId { get; init; }

    /// <summary>Gets the count session.</summary>
    public Guid? SessionId { get; init; }

    /// <summary>Gets the load unit.</summary>
    public Guid? LoadUnitId { get; init; }

    /// <summary>Gets the stock item.</summary>
    public Guid? StockItemId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets the bin of the step.</summary>
    public string? BinCode { get; init; }

    /// <summary>Gets the source bin.</summary>
    public string? SourceBinCode { get; init; }

    /// <summary>Gets the destination bin.</summary>
    public string? DestinationBinCode { get; init; }

    /// <summary>Gets the quantity verified so far.</summary>
    public decimal? ScannedQuantity { get; init; }

    /// <summary>Gets a value indicating whether more than ordered may be received.</summary>
    public bool? AllowOverReceipt { get; init; }

    /// <summary>Gets a value indicating whether the usual restriction is overridden.</summary>
    public bool? AllowOverride { get; init; }

    /// <summary>Gets a value indicating whether received goods are wrapped in a load unit.</summary>
    public bool? CreateLoadUnit { get; init; }

    /// <summary>Gets the container type.</summary>
    public string? ContainerType { get; init; }

    /// <summary>Gets the packing action: open, pack or seal.</summary>
    public string? Action { get; init; }

    /// <summary>Gets the weighed gross weight.</summary>
    public decimal? GrossWeightKg { get; init; }

    /// <summary>Gets the seal number.</summary>
    public string? SealNumber { get; init; }

    /// <summary>Gets why a pick is short.</summary>
    public string? ShortReason { get; init; }

    /// <summary>Gets the lot number.</summary>
    public string? LotNumber { get; init; }

    /// <summary>Gets the expiry day.</summary>
    public DateOnly? ExpirationDate { get; init; }

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; init; }

    /// <summary>Gets the delivery note of the supplier.</summary>
    public string? DeliveryNoteRef { get; init; }

    /// <summary>Gets a value indicating whether system quantities stay hidden.</summary>
    public bool? Blind { get; init; }

    /// <summary>Gets how counted quantities apply: add or set.</summary>
    public string? Mode { get; init; }

    /// <summary>Gets the transfer leg: move, ship or receive.</summary>
    public string? Leg { get; init; }

    /// <summary>Gets the transfer order.</summary>
    public Guid? TransferOrderId { get; init; }

    /// <summary>Gets a value indicating whether the transfer receipt is the last one.</summary>
    public bool? Final { get; init; }

    /// <summary>Gets the damaged quantity.</summary>
    public decimal? DamagedQty { get; init; }

    /// <summary>Gets the lines scanned so far.</summary>
    public IReadOnlyList<ScanFlowLine>? Lines { get; init; }

    /// <summary>Gets the scans of a count burst.</summary>
    public IReadOnlyList<ScanBurstEntry>? Scans { get; init; }
}
