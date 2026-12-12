// <copyright file="StockTerminalScan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// One scan sent by a handheld barcode terminal (table "stock_terminal_scans"). The device and its own scan id are unique, so a
/// terminal that lost the answer can send the scan again and gets the first answer back with no second movement.
/// </summary>
/// <param name="deviceId">The device that scanned.</param>
/// <param name="clientScanId">The id the device gave to the scan.</param>
/// <param name="operation">The operation ("receipt", "pick", "transfer" or "count").</param>
/// <param name="userId">The user that scanned, if known.</param>
/// <param name="payloadJson">The scan as sent, as JSON text.</param>
public sealed class StockTerminalScan(string deviceId, string clientScanId, string operation, Guid? userId, string payloadJson) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The operation of a goods receipt.
    /// </summary>
    public const string Receipt = "receipt";

    /// <summary>
    /// The operation of a pick confirmation.
    /// </summary>
    public const string Pick = "pick";

    /// <summary>
    /// The operation of a transfer between two bins.
    /// </summary>
    public const string Transfer = "transfer";

    /// <summary>
    /// The operation of a stocktake count.
    /// </summary>
    public const string Count = "count";

    /// <summary>
    /// The maximum length of a device id and of a scan id.
    /// </summary>
    public const int IdMaxLength = 100;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the device that scanned.
    /// </summary>
    public string DeviceId { get; } = deviceId;

    /// <summary>
    /// Gets the id the device gave to the scan.
    /// </summary>
    public string ClientScanId { get; } = clientScanId;

    /// <summary>
    /// Gets the operation.
    /// </summary>
    public string Operation { get; } = operation;

    /// <summary>
    /// Gets the user that scanned, if known.
    /// </summary>
    public Guid? UserId { get; } = userId;

    /// <summary>
    /// Gets the scan as sent, as JSON text.
    /// </summary>
    public string PayloadJson { get; } = payloadJson;

    /// <summary>
    /// Gets the answer of the scan as JSON text, once the scan was applied.
    /// </summary>
    public string? ResultJson { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the answer of the scan, which a resend gets back.
    /// </summary>
    /// <param name="resultJson">The answer as JSON text.</param>
    public void Complete(string resultJson) => ResultJson = resultJson;
}
