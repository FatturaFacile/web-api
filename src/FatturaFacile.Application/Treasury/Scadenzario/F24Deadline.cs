// <copyright file="F24Deadline.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Scadenzario;

/// <summary>A deadline of the tax calendar.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="Period">The period.</param>
/// <param name="DueDate">The day, moved to the next working day.</param>
/// <param name="NominalDate">The statutory day.</param>
/// <param name="TaxCodes">The codes usually paid.</param>
public sealed record F24Deadline(string Kind, string Period, DateOnly DueDate, DateOnly NominalDate, IReadOnlyList<string> TaxCodes);
