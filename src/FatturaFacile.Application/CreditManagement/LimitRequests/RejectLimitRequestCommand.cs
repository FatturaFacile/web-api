// <copyright file="RejectLimitRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Rejects a credit limit request.</summary>
public sealed record RejectLimitRequestCommand : ICommand<LimitRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the request.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the note that explains the decision.</summary>
    public Optional<string?> DecisionNote { get; init; }
}
