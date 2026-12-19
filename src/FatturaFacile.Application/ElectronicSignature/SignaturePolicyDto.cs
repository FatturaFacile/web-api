// <copyright file="SignaturePolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The policy that applies to a document: the lowest tier it may be signed with and the template that sets it, if any.</summary>
/// <param name="MinimumLevel">The lowest tier.</param>
/// <param name="Template">The template that applies, or <see langword="null"/> when the statutory policy applies alone.</param>
public sealed record SignaturePolicyDto(string MinimumLevel, SignatureTemplateDto? Template);
