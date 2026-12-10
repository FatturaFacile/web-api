// <copyright file="ApproveMarginOverrideCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.MarginOverrides;

/// <summary>
/// Authorizes a sales document whose margin is below the policy minimum
/// ("POST /api/v1/pricing/margin-overrides/approve").
/// </summary>
public sealed record ApproveMarginOverrideCommand : ICommand<MarginOverrideApprovalDto>, ITransactionalRequest
{
    /// <summary>Gets the document type (required: sales_quote or sales_order).</summary>
    public Optional<string?> DocumentType { get; init; }

    /// <summary>Gets the document (required).</summary>
    public Optional<Guid?> DocumentId { get; init; }

    /// <summary>Gets the notes (at most 2000 characters).</summary>
    public Optional<string?> Notes { get; init; }
}
