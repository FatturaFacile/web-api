// <copyright file="RejectRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Rejects a pending request and releases the amount it reserved; a rejected request stays rejected.</summary>
public sealed record RejectRequestCommand : ICommand<LmRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the request.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason, or null for "Rejected".</summary>
    public string? Reason { get; init; }
}
