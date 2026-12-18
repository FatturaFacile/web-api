// <copyright file="CreateTimeBadgeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Links a badge code to a user, so the punches of a reader are recorded for them.</summary>
public sealed record CreateTimeBadgeCommand : ICommand<TimeBadgeDto>, ITransactionalRequest
{
    /// <summary>Gets the user.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> BadgeCode { get; init; }

    /// <summary>Gets the active flag.</summary>
    public Optional<bool?> IsActive { get; init; }
}
