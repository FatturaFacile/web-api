// <copyright file="ApprovePricingOverrideCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.PricingGuardrails;

/// <summary>
/// Approves the margin override of a pricing guardrail ("POST /api/v1/sales-bounded-context/pricing-guardrails/{id}/approve-override").
/// </summary>
public sealed record ApprovePricingOverrideCommand : ICommand<SbcPricingGuardrailDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the identifier of the record.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the reason.
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
