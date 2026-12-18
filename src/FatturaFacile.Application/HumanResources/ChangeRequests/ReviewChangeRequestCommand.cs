// <copyright file="ReviewChangeRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.ChangeRequests;

/// <summary>Approves or rejects a change request.</summary>
public sealed record ReviewChangeRequestCommand : ICommand<ProfileChangeRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the request.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the decision: approved or rejected.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets why it was rejected.</summary>
    public Optional<string?> RejectionReason { get; init; }
}
