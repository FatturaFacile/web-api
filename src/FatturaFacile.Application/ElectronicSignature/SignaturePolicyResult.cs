// <copyright file="SignaturePolicyResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The policy that applies to a document.</summary>
/// <param name="MinimumLevel">The lowest tier the document may be signed with.</param>
/// <param name="Template">The template that applies, if any.</param>
public sealed record SignaturePolicyResult(string MinimumLevel, SignatureTemplate? Template);
