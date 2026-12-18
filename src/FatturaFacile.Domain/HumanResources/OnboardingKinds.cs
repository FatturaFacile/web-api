// <copyright file="OnboardingKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The kinds of checklist and template: the same tables serve the arrival and the departure of an employee.</summary>
public static class OnboardingKinds
{
    /// <summary>The arrival of an employee.</summary>
    public const string Onboarding = "onboarding";

    /// <summary>The departure of an employee.</summary>
    public const string Offboarding = "offboarding";

    /// <summary>Gets the kinds.</summary>
    public static IReadOnlyList<string> All { get; } = [Onboarding, Offboarding];
}
