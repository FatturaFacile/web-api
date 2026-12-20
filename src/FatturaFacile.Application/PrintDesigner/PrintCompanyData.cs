// <copyright file="PrintCompanyData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The company and brand of a document: the text values and the pictures of the letterhead.</summary>
/// <param name="Values">The text of the Company.* and Brand.* data paths.</param>
/// <param name="Images">The pictures by data path (Brand.Logo, Brand.SecondaryLogo).</param>
public sealed record PrintCompanyData(IReadOnlyDictionary<string, string> Values, IReadOnlyDictionary<string, PrintImage> Images);
