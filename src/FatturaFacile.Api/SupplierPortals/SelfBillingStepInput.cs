// <copyright file="SelfBillingStepInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.SupplierPortals;

/// <summary>Why a step is taken.</summary>
/// <param name="Reason">The reason.</param>
public sealed record SelfBillingStepInput(string? Reason);
