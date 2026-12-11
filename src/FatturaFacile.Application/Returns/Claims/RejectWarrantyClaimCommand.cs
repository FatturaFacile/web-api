// <copyright file="RejectWarrantyClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Refuses an open claim ("POST /api/v1/returns/claims/{id}/reject"); only an approver can.
/// </summary>
public sealed record RejectWarrantyClaimCommand : ICommand<WarrantyClaimDto>, ITransactionalRequest
{
    /// <summary>The longest reason.</summary>
    public const int ReasonMaxLength = 2000;

    /// <summary>Gets the claim.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets why the claim is refused.</summary>
    public Optional<string?> Reason { get; init; }
}
