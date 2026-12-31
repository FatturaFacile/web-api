// <copyright file="RecipientCuCausals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.WithholdingRecipients;

/// <summary>Ministerial causals of the Italian CU certification.</summary>
public static class RecipientCuCausals
{
    /// <summary>Gets all accepted causals.</summary>
    public static IReadOnlyList<string> All { get; } = ["A", "M", "M1", "B", "N", "Q", "R", "V"];
}
