// <copyright file="OffboardingTaskPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>A task an offboarding checklist is started with.</summary>
/// <param name="Title">The title.</param>
/// <param name="Code">The code, one of the offboarding task codes.</param>
/// <param name="DueAfterDays">The days after the termination date the task is due; negative before it.</param>
public sealed record OffboardingTaskPlan(string Title, string Code, int DueAfterDays);
