// <copyright file="MrpInputs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>What a run nets: the items, their demand, expected receipts and free stock.</summary>
/// <param name="Items">The items by identifier.</param>
/// <param name="Start">The first day of the horizon.</param>
/// <param name="End">The last day of the horizon.</param>
public sealed record MrpInputs(IReadOnlyDictionary<Guid, ManufacturingItem> Items, DateOnly Start, DateOnly End)
{
    /// <summary>Gets the demand by item.</summary>
    public IDictionary<Guid, IList<MrpRequirement>> Demand { get; } = new Dictionary<Guid, IList<MrpRequirement>>();

    /// <summary>Gets the expected receipts by item.</summary>
    public IDictionary<Guid, IList<MrpReceipt>> Receipts { get; } = new Dictionary<Guid, IList<MrpReceipt>>();

    /// <summary>Gets the free stock by item.</summary>
    public IDictionary<Guid, decimal> OnHand { get; } = new Dictionary<Guid, decimal>();

    /// <summary>Moves past due dates to the start of the horizon.</summary>
    /// <param name="date">The date.</param>
    /// <returns>The date, or the start.</returns>
    public DateOnly Clamp(DateOnly date) => date < Start ? Start : date;

    /// <summary>Adds a demand of a planned item inside the horizon.</summary>
    /// <param name="itemId">The item.</param>
    /// <param name="requirement">The demand.</param>
    public void Require(Guid itemId, MrpRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(requirement);
        if (requirement.Quantity <= 0m || requirement.Date > End || !Items.ContainsKey(itemId))
        {
            return;
        }

        if (!Demand.TryGetValue(itemId, out var rows))
        {
            Demand[itemId] = rows = [];
        }

        rows.Add(requirement with { Date = Clamp(requirement.Date) });
    }

    /// <summary>Adds an expected receipt of a planned item inside the horizon.</summary>
    /// <param name="itemId">The item.</param>
    /// <param name="receipt">The receipt.</param>
    public void Expect(Guid itemId, MrpReceipt receipt)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        if (receipt.Quantity <= 0m || receipt.Date > End || !Items.ContainsKey(itemId))
        {
            return;
        }

        if (!Receipts.TryGetValue(itemId, out var rows))
        {
            Receipts[itemId] = rows = [];
        }

        rows.Add(receipt with { Date = Clamp(receipt.Date) });
    }
}
