// <copyright file="SelfBillingArtifactsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The stored files of a run.</summary>
/// <param name="HasXml">The has xml.</param>
/// <param name="HasPdf">The has pdf.</param>
/// <param name="XmlSha256">The xml sha256.</param>
/// <param name="PdfSha256">The pdf sha256.</param>
/// <param name="GenerationCount">The generation count.</param>
public sealed record SelfBillingArtifactsDto(bool HasXml, bool HasPdf, string? XmlSha256, string? PdfSha256, int GenerationCount);
