// <copyright file="IntrastatSkippedRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>A row of an invoice that the generation did not declare.</summary>
/// <param name="Document">The number of the invoice.</param>
/// <param name="Description">The description of the row.</param>
/// <param name="Reason">Why: "unclassified" or "zero_amount".</param>
public sealed record IntrastatSkippedRow(string Document, string Description, string Reason);
