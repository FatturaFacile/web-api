// <copyright file="SaveResourceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>Sets the rates and capacity of a member of the company.</summary>
public sealed record SaveResourceCommand : ICommand<PersonResourceDto>, ITransactionalRequest
{
    /// <summary>Gets the person.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the display name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the internal cost per hour.</summary>
    public Optional<decimal?> InternalHourlyCost { get; init; }

    /// <summary>Gets the billed rate per hour.</summary>
    public Optional<decimal?> BillingHourlyRate { get; init; }

    /// <summary>Gets the weekly capacity.</summary>
    public Optional<decimal?> WeeklyCapacityHours { get; init; }

    /// <summary>Gets a value indicating whether the person can be planned.</summary>
    public Optional<bool?> IsActive { get; init; }
}
