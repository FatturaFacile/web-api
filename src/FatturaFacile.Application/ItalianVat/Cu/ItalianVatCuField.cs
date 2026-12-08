// <copyright file="ItalianVatCuField.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// The position of a field in a record.
/// </summary>
/// <param name="Start">The 1-based position.</param>
/// <param name="Length">The length.</param>
/// <param name="Kind">The kind.</param>
public sealed record ItalianVatCuField(int Start, int Length, ItalianVatCuFieldKind Kind);
