// <copyright file="OnboardingActionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The body of an onboarding action.</summary>
/// <param name="Reason">The reason.</param>
/// <param name="Notes">The notes.</param>
public sealed record OnboardingActionInput(string? Reason, string? Notes);
