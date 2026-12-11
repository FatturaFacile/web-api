// <copyright file="TrackingValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// The technical warehouse characteristics of a received line (Laravel "TrackingValidator"): the lot of a lot-tracked item, one
/// unit serial number per unit of a serial-tracked item, the expiration date of an item with a shelf life, and a quantity that
/// reconciles with the accepted quantity of the line.
/// </summary>
/// <param name="serials">The serial numbers already in the warehouse.</param>
public sealed class TrackingValidator(IRepository<StockSerialNumber> serials)
{
    /// <summary>
    /// Checks the tracking entries of a line.
    /// </summary>
    /// <param name="item">The stock item of the line, <see langword="null"/> skips the check.</param>
    /// <param name="entries">The entries.</param>
    /// <param name="netQuantity">The received quantity minus the rejected one.</param>
    /// <param name="lineNumber">The position of the line in the request, from 1.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the line is valid.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The entries are not valid.</exception>
    public Task ValidateAsync(StockItem? item, IReadOnlyList<TrackingEntry> entries, decimal netQuantity, int lineNumber, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entries);
        return ValidateCoreAsync(item, entries, netQuantity, lineNumber, cancellationToken);
    }

    private static void CheckEmpty(TrackingRequirements requirements, int lineNumber)
    {
        if (requirements.SerialRequired)
        {
            throw GoodsReceivingErrors.Tracking(GoodsReceivingErrors.SerialRequired, lineNumber);
        }

        if (requirements.LotRequired)
        {
            throw GoodsReceivingErrors.Tracking(GoodsReceivingErrors.LotRequired, lineNumber);
        }

        if (requirements.ExpiryRequired)
        {
            throw GoodsReceivingErrors.Tracking(GoodsReceivingErrors.ExpiryRequired, lineNumber);
        }
    }

    private static HashSet<string> CheckEntries(TrackingRequirements requirements, IReadOnlyList<TrackingEntry> entries, int lineNumber)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in entries)
        {
            var serial = (entry.SerialNumber ?? string.Empty).Trim();
            var lot = (entry.LotNumber ?? string.Empty).Trim();
            if (requirements.SerialRequired)
            {
                if (serial.Length == 0)
                {
                    throw GoodsReceivingErrors.Tracking(GoodsReceivingErrors.SerialRequired, lineNumber);
                }

                if (ToleranceEvaluator.Round(entry.Quantity) != 1m)
                {
                    throw GoodsReceivingErrors.Tracking(GoodsReceivingErrors.SerialQuantityMustBeOne, lineNumber, serial);
                }

                if (!seen.Add(serial))
                {
                    throw GoodsReceivingErrors.Tracking(GoodsReceivingErrors.SerialDuplicate, lineNumber, serial);
                }
            }

            if (requirements.LotRequired && lot.Length == 0)
            {
                throw GoodsReceivingErrors.Tracking(GoodsReceivingErrors.LotRequired, lineNumber);
            }

            if (requirements.ExpiryRequired && entry.ExpirationDate is null)
            {
                throw GoodsReceivingErrors.Tracking(GoodsReceivingErrors.ExpiryRequired, lineNumber);
            }
        }

        return seen;
    }

    private async Task ValidateCoreAsync(StockItem? item, IReadOnlyList<TrackingEntry> entries, decimal netQuantity, int lineNumber, CancellationToken cancellationToken)
    {
        if (item is null)
        {
            return;
        }

        var requirements = TrackingRequirements.Of(item);
        if (netQuantity <= 0m)
        {
            if (entries.Count > 0)
            {
                throw GoodsReceivingErrors.TrackingMismatch(lineNumber, 0m, entries.Sum(e => e.Quantity));
            }

            return;
        }

        if (entries.Count == 0)
        {
            CheckEmpty(requirements, lineNumber);
            return;
        }

        var seen = CheckEntries(requirements, entries, lineNumber);
        var total = ToleranceEvaluator.Round(entries.Sum(e => e.Quantity));
        if (total != ToleranceEvaluator.Round(netQuantity))
        {
            throw GoodsReceivingErrors.TrackingMismatch(lineNumber, ToleranceEvaluator.Round(netQuantity), total);
        }

        if (seen.Count == 0)
        {
            return;
        }

        var itemId = item.Id;
        var known = (await serials.ListAsync(s => s.StockItemId == itemId && seen.Contains(s.SerialNumber), cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (known is not null)
        {
            throw GoodsReceivingErrors.Tracking(GoodsReceivingErrors.SerialDuplicate, lineNumber, known.SerialNumber);
        }
    }
}
