// <copyright file="ReclassifiedRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// A row of a reclassified statement: a heading, the sum of the accounts of its prefixes, or a subtotal of earlier rows.
/// </summary>
/// <param name="Code">The row code.</param>
/// <param name="Label">The label.</param>
/// <param name="RowType">The row type: heading, accounts or subtotal.</param>
/// <param name="Amount">The amount with four decimals; <see langword="null"/> for a heading.</param>
public sealed record ReclassifiedRowDto(string Code, string Label, string RowType, string? Amount);
