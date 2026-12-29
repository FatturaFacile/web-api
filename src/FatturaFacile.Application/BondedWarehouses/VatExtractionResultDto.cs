// <copyright file="VatExtractionResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Result of an extraction: the preview, or the register row written.
/// </summary>
/// <param name="Preview">The preview.</param>
/// <param name="Entry">The register row.</param>
public sealed record VatExtractionResultDto(VatExtractionPreviewDto? Preview, VatRegisterDto? Entry);
