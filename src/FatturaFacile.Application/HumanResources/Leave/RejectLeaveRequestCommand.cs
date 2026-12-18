// <copyright file="RejectLeaveRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Rejects a pending request and frees its hours; rejecting a rejected one changes nothing.</summary>
public sealed record RejectLeaveRequestCommand : ICommand<LeaveRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the request.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
