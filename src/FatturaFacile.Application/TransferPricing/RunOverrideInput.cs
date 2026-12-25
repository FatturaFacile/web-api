// <copyright file="RunOverrideInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A manual reclassification sent with a preview or a simulation.</summary>
/// <param name="SourceReferenceId">The cost.</param>
/// <param name="Classification">The new treatment.</param>
/// <param name="Note">The audit note.</param>
public sealed record RunOverrideInput(string? SourceReferenceId, string? Classification, string? Note);
