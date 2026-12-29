// <copyright file="DischargePlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// Chooses the lots a discharge is taken from and apportions value, duty, VAT and guarantee to each part. Nothing is written.
/// FIFO takes the oldest lots first; a specific MRN discharge takes exactly the lots named.
/// </summary>
public static class DischargePlanner
{
    /// <summary>Plans a first-in first-out discharge.</summary>
    /// <param name="dischargeType">The discharge type.</param>
    /// <param name="candidates">The lots of the product.</param>
    /// <param name="quantity">The quantity.</param>
    /// <returns>The parts.</returns>
    /// <exception cref="BusinessRuleViolationException">The quantity or weight is not available.</exception>
    public static IReadOnlyList<DischargePart> Fifo(string dischargeType, IEnumerable<BondedMrnLot> candidates, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        if (quantity <= 0m)
        {
            throw NotPositive();
        }

        var open = candidates
            .Where(l => l.RemainingQuantity > 0m)
            .OrderBy(l => l.EntryDate)
            .ThenBy(l => l.CreatedAt)
            .ThenBy(l => l.Id)
            .ToList();
        var available = open.Sum(l => l.RemainingQuantity);
        if (available < quantity)
        {
            throw Insufficient(mrn: null, available, quantity);
        }

        var parts = new List<DischargePart>();
        var left = quantity;
        foreach (var lot in open)
        {
            if (left <= 0m)
            {
                break;
            }

            var take = Math.Min(left, lot.RemainingQuantity);
            parts.Add(Apportion(lot, take, explicitWeight: null, dischargeType));
            left -= take;
        }

        return parts;
    }

    /// <summary>Plans a discharge of the named lots.</summary>
    /// <param name="dischargeType">The discharge type.</param>
    /// <param name="candidates">The lots named.</param>
    /// <param name="allocations">The quantity per lot.</param>
    /// <returns>The parts.</returns>
    /// <exception cref="BusinessRuleViolationException">The quantity or weight is not available.</exception>
    /// <exception cref="EntityNotFoundException">A named lot is not among the candidates.</exception>
    public static IReadOnlyList<DischargePart> Specific(string dischargeType, IEnumerable<BondedMrnLot> candidates, IReadOnlyList<DischargeAllocation> allocations)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        ArgumentNullException.ThrowIfNull(allocations);
        if (allocations.Count == 0)
        {
            throw NotPositive();
        }

        var byId = candidates.ToDictionary(l => l.Id);
        var parts = new List<DischargePart>();
        var used = new Dictionary<Guid, (decimal Quantity, decimal Weight, decimal Release)>();
        foreach (var row in allocations)
        {
            if (!byId.TryGetValue(row.MrnLotId, out var lot))
            {
                throw new EntityNotFoundException(
                    "bonded_lot_not_found",
                    "MRN lot not found.",
                    new Dictionary<string, object?>(StringComparer.Ordinal) { ["lot"] = row.MrnLotId });
            }

            if (row.Quantity <= 0m)
            {
                throw NotPositive();
            }

            // A lot named twice is apportioned against what the earlier rows of the same discharge left.
            var before = used.GetValueOrDefault(lot.Id);
            if (before.Quantity + row.Quantity > lot.RemainingQuantity)
            {
                throw Insufficient(lot.MrnNumber, lot.RemainingQuantity, before.Quantity + row.Quantity);
            }

            // A usual handling consumes nothing, so every row of it is apportioned against the whole balance.
            var consumed = string.Equals(dischargeType, BondedWarehouseVocabulary.UsualHandling, StringComparison.Ordinal) ? default : before;
            var part = Apportion(lot, row.Quantity, row.NetWeightKg, dischargeType, consumed);
            used[lot.Id] = (before.Quantity + row.Quantity, before.Weight + part.NetWeightKg, before.Release + part.CguReleaseAmount);
            parts.Add(part);
        }

        return parts;
    }

    private static DischargePart Apportion(
        BondedMrnLot lot,
        decimal quantity,
        decimal? explicitWeight,
        string dischargeType,
        (decimal Quantity, decimal Weight, decimal Release) consumed = default)
    {
        var initial = lot.InitialQuantity;
        var remaining = lot.RemainingQuantity - consumed.Quantity;
        var remainingWeight = Math.Max(0m, lot.RemainingNetWeightKg - consumed.Weight);
        var weight = explicitWeight ?? (quantity >= remaining
            ? remainingWeight
            : ProportionalShare.Of(lot.InitialNetWeightKg, initial, remaining, quantity, 3));
        if (weight > remainingWeight)
        {
            throw new BusinessRuleViolationException(
                "insufficient_remaining_weight",
                "The remaining net weight is insufficient.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["mrn"] = lot.MrnNumber });
        }

        var value = ProportionalShare.Of(lot.CustomsStatisticalValue, initial, remaining, quantity);
        var duty = ProportionalShare.Of(lot.SuspendedDutyAmount, initial, remaining, quantity);
        var vat = ProportionalShare.Of(lot.SuspendedVatAmount, initial, remaining, quantity);
        var debt = !string.Equals(dischargeType, BondedWarehouseVocabulary.UsualHandling, StringComparison.Ordinal);
        var due = string.Equals(dischargeType, BondedWarehouseVocabulary.Im4FreeCirculation, StringComparison.Ordinal);
        var release = debt ? Math.Min(Math.Max(0m, lot.CguEngagedAmount - consumed.Release), duty + vat) : 0m;
        var extinguished = debt && !due;
        return new DischargePart(
            lot,
            quantity,
            weight,
            value,
            duty,
            vat,
            release,
            due ? duty : 0m,
            due ? vat : 0m,
            extinguished ? duty : 0m,
            extinguished ? vat : 0m);
    }

    private static BusinessRuleViolationException NotPositive() =>
        new("quantity_must_be_positive", "The quantity must be greater than zero.");

    private static BusinessRuleViolationException Insufficient(string? mrn, decimal available, decimal requested) =>
        new(
            "insufficient_remaining_quantity",
            "The remaining quantity in the warehouse is insufficient.",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["mrn"] = mrn,
                ["available"] = available.ToString("0.####", CultureInfo.InvariantCulture),
                ["requested"] = requested.ToString("0.####", CultureInfo.InvariantCulture),
            });
}
