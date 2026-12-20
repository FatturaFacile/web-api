// <copyright file="IntrastatLineBuild.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Intrastat;

/// <summary>The lines that the rows of the invoices make.</summary>
/// <param name="Lines">The lines, not stored yet.</param>
/// <param name="Skipped">The rows that were not declared.</param>
/// <param name="Warnings">What the user still has to complete.</param>
public sealed record IntrastatLineBuild(
    IReadOnlyList<IntrastatDeclarationLine> Lines,
    IReadOnlyList<IntrastatSkippedRow> Skipped,
    IReadOnlyList<string> Warnings);
