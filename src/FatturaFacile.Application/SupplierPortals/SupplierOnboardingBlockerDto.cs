// <copyright file="SupplierOnboardingBlockerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Something that keeps an onboarding from being approved.</summary>
/// <param name="Code">The kind.</param>
/// <param name="Detail">What it refers to.</param>
public sealed record SupplierOnboardingBlockerDto(string Code, string? Detail);
