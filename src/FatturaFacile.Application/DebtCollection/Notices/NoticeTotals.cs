// <copyright file="NoticeTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>The amounts of a notice.</summary>
/// <param name="Principal">The sum of the overdue amounts.</param>
/// <param name="Interest">The sum of the interest.</param>
/// <param name="Total">The principal plus the interest plus the fee.</param>
public sealed record NoticeTotals(decimal Principal, decimal Interest, decimal Total);
