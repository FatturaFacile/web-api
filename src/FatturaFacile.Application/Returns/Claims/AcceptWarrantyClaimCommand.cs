// <copyright file="AcceptWarrantyClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Accepts an open claim ("POST /api/v1/returns/claims/{id}/accept"); only an approver can, and a claim the warranty did not cover
/// needs "override_validity".
/// </summary>
public sealed record AcceptWarrantyClaimCommand : ICommand<WarrantyClaimDto>, ITransactionalRequest
{
    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>Gets the claim.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the notes of the decision.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets a value indicating whether the claim is accepted although the warranty did not cover it.</summary>
    public Optional<bool?> OverrideValidity { get; init; }
}
