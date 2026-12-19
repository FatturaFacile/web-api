// <copyright file="StartOffboardingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Starts the offboarding checklist of an employee who has left.</summary>
public sealed record StartOffboardingCommand : ICommand<OffboardingChecklistDto>, ITransactionalRequest
{
    /// <summary>Gets the employee who leaves.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the offboarding template; the oldest one is used when it is not sent.</summary>
    public Optional<Guid?> TemplateId { get; init; }
}
