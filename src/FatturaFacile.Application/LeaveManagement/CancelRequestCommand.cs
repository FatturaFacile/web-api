// <copyright file="CancelRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Cancels a pending request, or an approved request that starts after today, and releases its amount.</summary>
public sealed record CancelRequestCommand : ICommand<LmRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the request.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason, or null for "Cancelled".</summary>
    public string? Reason { get; init; }
}
