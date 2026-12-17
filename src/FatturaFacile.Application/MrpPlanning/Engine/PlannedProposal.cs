// <copyright file="PlannedProposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>A proposal being calculated; the schedule moves its dates and adds exceptions.</summary>
public sealed class PlannedProposal
{
    /// <summary>Gets the temporary identifier used by pegging and blocks.</summary>
    public Guid Id { get; init; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the proposal type.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets the item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the low-level code.</summary>
    public int LowLevelCode { get; set; }

    /// <summary>Gets or sets the gross requirement.</summary>
    public decimal GrossQty { get; set; }

    /// <summary>Gets or sets the projected stock before the order.</summary>
    public decimal ProjectedOnHandQty { get; set; }

    /// <summary>Gets or sets the net requirement.</summary>
    public decimal NetQty { get; set; }

    /// <summary>Gets or sets the required quantity.</summary>
    public decimal RequiredQty { get; set; }

    /// <summary>Gets or sets the lot-sized quantity.</summary>
    public decimal SuggestedQty { get; set; }

    /// <summary>Gets or sets the need date.</summary>
    public DateOnly NeedBy { get; set; }

    /// <summary>Gets or sets the release date.</summary>
    public DateOnly ReleaseBy { get; set; }

    /// <summary>Gets or sets the planned start.</summary>
    public DateOnly PlannedStart { get; set; }

    /// <summary>Gets or sets the planned end.</summary>
    public DateOnly PlannedEnd { get; set; }

    /// <summary>Gets or sets the covered demand.</summary>
    public IList<MrpPeg> Pegging { get; set; } = [];

    /// <summary>Gets the exception codes.</summary>
    public ICollection<string> Exceptions { get; } = [];

    /// <summary>Gets or sets the bill of materials.</summary>
    public Guid? BomId { get; set; }

    /// <summary>Gets or sets the work center.</summary>
    public Guid? WorkCenterId { get; set; }

    /// <summary>Gets or sets the open supply an advice is about.</summary>
    public string? SupplyReference { get; set; }

    /// <summary>Adds an exception once.</summary>
    /// <param name="code">The code.</param>
    public void AddException(string code)
    {
        if (!Exceptions.Contains(code, StringComparer.Ordinal))
        {
            Exceptions.Add(code);
        }
    }
}
