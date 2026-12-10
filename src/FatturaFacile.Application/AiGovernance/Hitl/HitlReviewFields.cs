// <copyright file="HitlReviewFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.Hitl;

/// <summary>
/// The decision of a reviewer on an AI result that waits in the register (Laravel "ReviewHitlRequest").
/// </summary>
public abstract record HitlReviewFields
{
    /// <summary>Gets the record of the register.</summary>
    public Guid AuditLogId { get; init; }

    /// <summary>Gets the notes of the reviewer, at most 2000 characters; required to reject.</summary>
    public Optional<string?> Notes { get; init; }
}
