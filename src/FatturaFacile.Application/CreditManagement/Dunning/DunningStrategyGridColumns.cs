// <copyright file="DunningStrategyGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>The grid columns of the dunning strategies.</summary>
public static class DunningStrategyGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<CreditDunningStrategy> Map { get; } = new GridColumnMap<CreditDunningStrategy>()
        .Add("id", e => e.Id)
        .Add("name", e => e.Name)
        .Add("is_default", e => e.IsDefault)
        .Add("is_active", e => e.IsActive);
}
