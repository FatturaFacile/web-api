// <copyright file="ReleaseCustomerHoldCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Releases an active credit hold of a sales order ("POST /api/v1/invoicing/customer-credit/holds/{holdId}/release").
/// </summary>
/// <param name="HoldId">The hold to release.</param>
public sealed record ReleaseCustomerHoldCommand(Guid HoldId) : ICommand<HoldReleaseDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the release notes (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
