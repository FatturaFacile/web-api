// <copyright file="OffboardingTemplateFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>The writable values of an offboarding template.</summary>
public abstract record OffboardingTemplateFields
{
    /// <summary>Gets the name, unique within the company.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the tasks.</summary>
    public Optional<IReadOnlyList<OffboardingTaskInput>?> Tasks { get; init; }
}
