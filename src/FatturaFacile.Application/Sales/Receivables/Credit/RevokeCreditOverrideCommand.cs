// <copyright file="RevokeCreditOverrideCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Revokes a credit override ("POST /api/v1/invoicing/receivables/overrides/{id}/revoke").
/// </summary>
/// <param name="Id">The override.</param>
public sealed record RevokeCreditOverrideCommand(Guid Id) : ICommand<CreditOverrideDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the revoke reason (at most 2000 characters).
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
