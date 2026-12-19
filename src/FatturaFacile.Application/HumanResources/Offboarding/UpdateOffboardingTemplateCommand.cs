// <copyright file="UpdateOffboardingTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Changes the name or the tasks of an offboarding template; checklists already started keep their tasks.</summary>
public sealed record UpdateOffboardingTemplateCommand : OffboardingTemplateFields, ICommand<OnboardingTemplateDto>, ITransactionalRequest
{
    /// <summary>Gets the template.</summary>
    public Guid Id { get; init; }
}
