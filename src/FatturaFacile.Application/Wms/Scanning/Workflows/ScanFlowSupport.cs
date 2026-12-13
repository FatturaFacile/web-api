// <copyright file="ScanFlowSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// The steps every flow shares.
/// </summary>
/// <param name="resolver">The resolver.</param>
/// <param name="bins">The bins.</param>
/// <param name="quants">The stock records.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScanFlowSupport(ScanResolver resolver, IRepository<WarehouseBin> bins, IRepository<StockQuant> quants, IUnitOfWork unitOfWork)
{
    /// <summary>Gets the quantity of a scan: the typed one, else the one in the code, else one.</summary>
    /// <param name="data">The data.</param>
    /// <param name="scan">The scan.</param>
    /// <returns>The quantity.</returns>
    public static decimal Quantity(ScanFlowData data, DecodedScan? scan)
    {
        ArgumentNullException.ThrowIfNull(data);
        return data.Quantity
            ?? (decimal.TryParse(scan?.Attribute("count"), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var counted)
                ? counted
                : 1m);
    }

    /// <summary>Refuses unknown and expired items and collects the remarks that do not stop the flow.</summary>
    /// <param name="resolution">The records.</param>
    /// <returns>The item and the warning codes.</returns>
    /// <exception cref="ScanRefusedException">The scan is refused.</exception>
    public static (ScannedItemInfo Item, List<string> Warnings) Usable(ScanResolution resolution)
    {
        ArgumentNullException.ThrowIfNull(resolution);
        var item = resolution.Item ?? throw ScanRefusedException.Because("unknown_item");
        var warnings = new List<string>();
        if (string.Equals(resolution.Expiry.Status, "expired", StringComparison.Ordinal))
        {
            throw ScanRefusedException.Because(
                "expired",
                ScanValues.Of(("date", resolution.Expiry.Date?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture))),
                ScanValues.Of(("expiry", resolution.Expiry)));
        }

        if (string.Equals(resolution.Expiry.Status, "near_expiry", StringComparison.Ordinal))
        {
            warnings.Add("near_expiry");
        }

        if (resolution.Lot?.IsQuarantined == true)
        {
            warnings.Add("lot_quarantined");
        }

        return (item, warnings);
    }

    /// <summary>The verdict of a successful check: success, or the first remark.</summary>
    /// <param name="code">The success code.</param>
    /// <param name="warnings">The remarks.</param>
    /// <param name="next">What to scan next.</param>
    /// <param name="parameters">The placeholders.</param>
    /// <param name="data">The data.</param>
    /// <returns>The verdict.</returns>
    public static ScanVerdict Passed(
        string code,
        IReadOnlyList<string> warnings,
        string? next,
        IReadOnlyDictionary<string, object?>? parameters = null,
        IReadOnlyDictionary<string, object?>? data = null)
    {
        ArgumentNullException.ThrowIfNull(warnings);
        return warnings.Count > 0
            ? ScanVerdict.Warning(warnings[0], next, parameters, ScanValues.Of(("warnings", warnings)), data)
            : ScanVerdict.Success(code, next, parameters, data);
    }

    /// <summary>Decodes and resolves a text.</summary>
    /// <param name="raw">The text.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The scan and its records.</returns>
    public async Task<(DecodedScan Scan, ScanResolution Resolution)> ReadAsync(string? raw, Guid? warehouseId, CancellationToken cancellationToken)
    {
        var decoded = resolver.Decode(raw ?? string.Empty);
        return (decoded, await resolver.ResolveAsync(decoded, warehouseId, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Writes the changes of a step, so that the next read of the same transaction sees them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task SaveAsync(CancellationToken cancellationToken) => _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    /// <summary>Finds the unlocked bin a code names.</summary>
    /// <param name="code">The barcode or code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="missing">The refusal when nothing is given.</param>
    /// <returns>The bin with its place.</returns>
    /// <exception cref="ScanRefusedException">The scan is refused.</exception>
    public async Task<(WarehouseBin Bin, ScannedBinInfo Place)> BinAsync(string? code, CancellationToken cancellationToken, string missing = "unknown_bin")
    {
        var text = code?.Trim() ?? string.Empty;
        if (text.Length == 0)
        {
            throw ScanRefusedException.Because(missing, ScanValues.Of((nameof(code), text)));
        }

        var bin = (await bins.ListAsync(b => b.Barcode == text || b.Code == text, cancellationToken).ConfigureAwait(false))
            .OrderBy(b => string.Equals(b.Barcode, text, StringComparison.Ordinal) ? 0 : 1)
            .FirstOrDefault() ?? throw ScanRefusedException.Because("unknown_bin", ScanValues.Of((nameof(code), text)));
        return bin.IsLocked
            ? throw ScanRefusedException.Because("bin_locked", ScanValues.Of(("code", bin.Code)))
            : (bin, await resolver.DescribeAsync(bin, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Gets the stock of an item in a bin.</summary>
    /// <param name="binId">The bin.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="lotId">The lot, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quantity on hand.</returns>
    public async Task<decimal> OnHandAsync(Guid? binId, Guid itemId, Guid? lotId, CancellationToken cancellationToken) =>
        (await quants.ListAsync(q => q.WarehouseBinId == binId && q.StockItemId == itemId && (lotId == null || q.LotId == lotId), cancellationToken).ConfigureAwait(false))
            .Sum(q => q.QuantityOnHand);
}
