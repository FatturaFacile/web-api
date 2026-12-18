// <copyright file="CancelOwnLeaveRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Leave;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Withdraws an own pending request, or an own approved one that has not started yet.</summary>
public sealed record CancelOwnLeaveRequestCommand : ICommand<LeaveRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the request.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
