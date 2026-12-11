// <copyright file="CreditSupplierReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Records the credit the supplier granted for a shipped return ("POST /api/v1/returns/supplier-returns/{id}/credit").
/// </summary>
public sealed record CreditSupplierReturnCommand : ICommand<SupplierReturnDto>, ITransactionalRequest
{
    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the credit the supplier granted.</summary>
    public Optional<decimal?> CreditReceived { get; init; }
}
