// <copyright file="LinkedDocumentReference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// A document the file refers to (DatiFattureCollegate or DatiDDT).
/// </summary>
/// <param name="Number">The number.</param>
/// <param name="Date">The date.</param>
/// <param name="LineNumbers">The lines of the file that refer to it, empty when it concerns the whole document.</param>
/// <param name="Item">The position of the referenced line in that document, if any.</param>
public sealed record LinkedDocumentReference(string Number, DateOnly Date, IReadOnlyList<int> LineNumbers, int? Item = null);
