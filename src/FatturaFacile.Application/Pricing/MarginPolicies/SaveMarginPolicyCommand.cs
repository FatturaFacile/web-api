// <copyright file="SaveMarginPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.MarginPolicies;

/// <summary>
/// Creates a margin policy (no <see cref="Id"/>) or updates one ("POST" and "PUT"/"PATCH" on
/// "/api/v1/pricing/margin-policies"); on an update the omitted fields keep their value.
/// </summary>
/// <param name="Id">The policy to update, or <see langword="null"/> to create one.</param>
public sealed record SaveMarginPolicyCommand(Guid? Id = null) : ICommand<MarginPolicyDto>, ITransactionalRequest
{
    /// <summary>Gets the scope (required on creation: GLOBAL, CATEGORY, PRODUCT or PRICE_LIST).</summary>
    public Optional<string?> Scope { get; init; }

    /// <summary>Gets the scoped record, required unless the scope is GLOBAL.</summary>
    public Optional<Guid?> ScopeId { get; init; }

    /// <summary>Gets the minimum margin in percent (required on creation, -100 to 100).</summary>
    public Optional<decimal?> MinMarginPercent { get; init; }

    /// <summary>Gets the cost basis (LAST_PURCHASE_COST or AVERAGE_COST).</summary>
    public Optional<string?> CostBasis { get; init; }

    /// <summary>Gets a value indicating whether a document below the margin is blocked.</summary>
    public Optional<bool?> BlockOnViolation { get; init; }

    /// <summary>Gets the role that may approve a below-margin document (at most 40 characters).</summary>
    public Optional<string?> RequiresApprovalRole { get; init; }
}
