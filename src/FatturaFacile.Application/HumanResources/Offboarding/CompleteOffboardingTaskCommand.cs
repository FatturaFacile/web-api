// <copyright file="CompleteOffboardingTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Marks a task of an offboarding checklist done.</summary>
/// <param name="Id">The task.</param>
public sealed record CompleteOffboardingTaskCommand(Guid Id) : ICommand<OnboardingTaskDto>, ITransactionalRequest;
