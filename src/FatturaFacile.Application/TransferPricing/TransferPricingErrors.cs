// <copyright file="TransferPricingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The refusals of the transfer pricing module; the codes are those of the "tp.error" keys of the frontend.</summary>
public static class TransferPricingErrors
{
    /// <summary>The agreement or its contract file does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException AgreementNotFound() => new("agreement_not_found", "Agreement not found.", parameters: null);

    /// <summary>The benchmark study does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException CorridorNotFound() => new("no_corridor", "Benchmark study not found.", parameters: null);

    /// <summary>The agreement recharges no shared cost center.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException SharedCentersRequired() =>
        new("shared_centers_required", "Select at least one shared cost center before activating the agreement.");

    /// <summary>A change of a shared reference study.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException GlobalReadOnly() => new("global_read_only", "The shared reference studies are read-only.");
}
