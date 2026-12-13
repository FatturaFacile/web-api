// <copyright file="ScanSubjectKey.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Wms.Scanning.Workflows;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// Names what an event writes to, so that events of different devices on the same record can be compared.
/// </summary>
public static class ScanSubjectKey
{
    private const int MaxLength = 160;

    /// <summary>Builds the key.</summary>
    /// <param name="workflow">The flow.</param>
    /// <param name="data">The data.</param>
    /// <returns>The key, or <see langword="null"/>.</returns>
    public static string? For(string workflow, ScanFlowData data)
    {
        ArgumentNullException.ThrowIfNull(workflow);
        ArgumentNullException.ThrowIfNull(data);
        var part = data switch
        {
            { PickLineId: { } id } => $"line:{id}",
            { TransferOrderId: { } id } => $"transfer:{id}",
            { PurchaseOrderId: { } id } => $"order:{id}",
            { LoadUnitId: { } id } => $"unit:{id}",
            { SessionId: { } id } => string.IsNullOrEmpty(data.BinCode) ? $"session:{id}" : $"session:{id}@{data.BinCode}",
            { StockItemId: { } id } => string.IsNullOrEmpty(data.SourceBinCode) ? $"item:{id}" : $"item:{id}@{data.SourceBinCode}",
            _ => null,
        };
        if (part is null)
        {
            return null;
        }

        var key = workflow + "|" + part;
        return key.Length > MaxLength ? workflow + "|h:" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(part))) : key;
    }
}
