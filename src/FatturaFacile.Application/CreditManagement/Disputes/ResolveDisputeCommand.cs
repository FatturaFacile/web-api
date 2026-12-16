// <copyright file="ResolveDisputeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>
/// Decides a dispute as upheld (the amount credited is required, never above the disputed amount) or rejected. The case of the
/// dispute re-reads its receivables and leaves the disputed status when no other dispute is open.
/// </summary>
public sealed record ResolveDisputeCommand : ICommand<DisputeDto>, ITransactionalRequest
{
    /// <summary>Gets the dispute.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the outcome: upheld or rejected.</summary>
    public Optional<string?> Outcome { get; init; }

    /// <summary>Gets the amount credited to the customer.</summary>
    public Optional<decimal?> CreditedAmount { get; init; }

    /// <summary>Gets the note of the decision.</summary>
    public Optional<string?> ResolutionNote { get; init; }
}
