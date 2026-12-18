// <copyright file="CreateOnboardingTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>Creates a list of onboarding tasks, each due some days after the start.</summary>
public sealed record CreateOnboardingTemplateCommand : ICommand<OnboardingTemplateDto>, ITransactionalRequest
{
    /// <summary>Gets the name, unique within the company.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the tasks.</summary>
    public Optional<IReadOnlyList<OnboardingTaskInput>?> Tasks { get; init; }
}
