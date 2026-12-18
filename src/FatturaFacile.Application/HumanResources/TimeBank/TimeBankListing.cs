// <copyright file="TimeBankListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>The columns of the time bank ledger a grid can sort and filter by.</summary>
public static class TimeBankListing
{
    /// <summary>Gets the columns of the ledger.</summary>
    public static GridColumnMap<TimeBankEntry> Entries { get; } = new GridColumnMap<TimeBankEntry>()
        .Add("id", x => x.Id)
        .Add("entry_type", x => x.EntryType)
        .Add("minutes", x => x.Minutes)
        .Add("effective_date", x => x.EffectiveDate);
}
