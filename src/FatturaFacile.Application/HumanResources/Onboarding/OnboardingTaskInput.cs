// <copyright file="OnboardingTaskInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>A task of an onboarding template, as it was sent.</summary>
/// <param name="Title">The title.</param>
/// <param name="DueAfterDays">The days after the start the task is due.</param>
public sealed record OnboardingTaskInput(Optional<string?> Title, Optional<int?> DueAfterDays);
