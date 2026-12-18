// <copyright file="ReleaseRetentionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Releases the guarantee retention of a project, in full or in part, once the release rule of the contract is met.</summary>
public sealed record ReleaseRetentionCommand : ICommand<RetentionEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the amount to release; everything held when not sent.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the date of the release; today when not sent.</summary>
    public Optional<DateOnly?> ReleaseDate { get; init; }

    /// <summary>Gets a value indicating whether the customer accepted the work (the rule "on acceptance").</summary>
    public Optional<bool?> AcceptanceConfirmed { get; init; }

    /// <summary>Gets the completed milestone (the rule "on milestone").</summary>
    public Optional<Guid?> MilestoneId { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
