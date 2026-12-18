// <copyright file="ChangeBillingStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Moves the billing contract of a project to another status.</summary>
public sealed record ChangeBillingStatusCommand : ICommand<BillingContractDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the target status.</summary>
    public Optional<string?> BillingStatus { get; init; }

    /// <summary>Gets the version read, when the caller wants the move refused if the contract changed.</summary>
    public Optional<int?> ExpectedVersion { get; init; }
}
