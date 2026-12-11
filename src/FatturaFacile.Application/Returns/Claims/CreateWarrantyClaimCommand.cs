// <copyright file="CreateWarrantyClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Raises a claim on a warranty ("POST /api/v1/returns/claims", Laravel "WarrantyService::createClaim"): the validity of the warranty
/// on the claim date is frozen on the claim.
/// </summary>
public sealed record CreateWarrantyClaimCommand : ICommand<WarrantyClaimDto>, ITransactionalRequest
{
    /// <summary>Gets the warranty.</summary>
    public Optional<Guid?> WarrantyId { get; init; }

    /// <summary>Gets the return authorisation that brings the goods back.</summary>
    public Optional<Guid?> RmaId { get; init; }

    /// <summary>Gets the day of the claim (default today).</summary>
    public Optional<DateOnly?> ClaimDate { get; init; }

    /// <summary>Gets what the customer claims.</summary>
    public Optional<string?> Description { get; init; }
}
