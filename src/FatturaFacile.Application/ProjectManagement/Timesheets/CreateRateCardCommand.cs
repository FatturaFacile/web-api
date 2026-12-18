// <copyright file="CreateRateCardCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Adds a rate card for a person or a role, optionally limited to one project.</summary>
public sealed record CreateRateCardCommand : ICommand<RateCardDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the person.</summary>
    public Optional<Guid?> UserId { get; init; }

    /// <summary>Gets the role.</summary>
    public Optional<string?> Role { get; init; }

    /// <summary>Gets the hourly cost.</summary>
    public Optional<decimal?> CostRate { get; init; }

    /// <summary>Gets the hourly billing rate.</summary>
    public Optional<decimal?> BillRate { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }
}
