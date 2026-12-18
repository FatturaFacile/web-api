// <copyright file="CompleteOnboardingTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>Marks an onboarding task done; the checklist is complete when no task is left open.</summary>
/// <param name="Id">The task.</param>
public sealed record CompleteOnboardingTaskCommand(Guid Id) : ICommand<OnboardingTaskDto>, ITransactionalRequest;
