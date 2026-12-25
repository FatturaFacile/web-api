// <copyright file="PreviewTaxonomyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The taxonomy of the preview.</summary>
/// <param name="Version">The release.</param>
/// <param name="Prefix">The element prefix.</param>
/// <param name="Namespace">The element namespace.</param>
/// <param name="EntryPoint">The schema.</param>
public sealed record PreviewTaxonomyDto(string Version, string Prefix, string Namespace, string EntryPoint);
