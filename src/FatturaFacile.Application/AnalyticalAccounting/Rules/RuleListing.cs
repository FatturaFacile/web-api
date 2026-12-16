// <copyright file="RuleListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>The columns of the list of derivation rules the grid can sort, filter and group by.</summary>
public static class RuleListing
{
    /// <summary>Gets the columns of the list.</summary>
    public static GridColumnMap<AnalyticalDerivationRule> Columns { get; } = new GridColumnMap<AnalyticalDerivationRule>()
        .Add("id", r => r.Id)
        .Add("name", r => r.Name)
        .Add("priority", r => r.Priority)
        .Add("is_active", r => r.IsActive)
        .Add("valid_from", r => r.ValidFrom)
        .Add("valid_to", r => r.ValidTo)
        .Add("journal_type", r => r.JournalType)
        .Add("counterparty_type", r => r.CounterpartyType)
        .Add("cost_element_type", r => r.CostElementType);
}
