// <copyright file="OffboardingTaskInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>A task of an offboarding template, as it was sent.</summary>
/// <param name="Title">The title.</param>
/// <param name="Code">The code of the task.</param>
/// <param name="DueAfterDays">The days after the start the task is due.</param>
public sealed record OffboardingTaskInput(Optional<string?> Title, Optional<string?> Code, Optional<int?> DueAfterDays);
