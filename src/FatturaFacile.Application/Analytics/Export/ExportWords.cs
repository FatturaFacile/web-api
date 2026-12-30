// <copyright file="ExportWords.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Export;

/// <summary>The translated captions of an export.</summary>
/// <param name="Total">"Total".</param>
/// <param name="Subtotal">"Subtotal".</param>
/// <param name="GrandTotal">"Grand total".</param>
/// <param name="Yes">"Yes".</param>
/// <param name="No">"No".</param>
public sealed record ExportWords(string Total, string Subtotal, string GrandTotal, string Yes, string No);
