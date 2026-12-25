// <copyright file="TextTemplateReference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A wording of the dossier (reference data); its title and body are translations.</summary>
/// <param name="TemplateKey">The key.</param>
/// <param name="Kind">The kind of wording.</param>
/// <param name="Family">IT, CH or ALL.</param>
/// <param name="SortOrder">The position.</param>
/// <param name="Placeholders">The "{{name}}" placeholders of the text.</param>
public sealed record TextTemplateReference(string TemplateKey, string Kind, string Family, int SortOrder, IReadOnlyList<string> Placeholders);
