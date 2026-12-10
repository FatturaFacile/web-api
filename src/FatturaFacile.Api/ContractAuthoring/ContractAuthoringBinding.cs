// <copyright file="ContractAuthoringBinding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Clauses;
using FatturaFacile.Application.ContractAuthoring.Rounds;

namespace FatturaFacile.Api.ContractAuthoring;

/// <summary>
/// Puts the identifiers of the route on the contract authoring commands that are bound from a body.
/// </summary>
internal static class ContractAuthoringBinding
{
    /// <summary>Puts the clause of the route on a version command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The clause of the route.</param>
    /// <returns>The command.</returns>
    public static AddContractClauseVersionCommand With(AddContractClauseVersionCommand body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }

    /// <summary>Puts the clause of the route on a state command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The clause of the route.</param>
    /// <returns>The command.</returns>
    public static TransitionContractClauseCommand With(TransitionContractClauseCommand body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }

    /// <summary>Puts the clause of the route on a fallback command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The clause of the route.</param>
    /// <returns>The command.</returns>
    public static AddContractClauseFallbackCommand With(AddContractClauseFallbackCommand body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }

    /// <summary>Puts the kind and the contract of the route on a negotiation round command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="kind">The kind of contract of the route.</param>
    /// <param name="id">The contract of the route.</param>
    /// <returns>The command.</returns>
    public static OpenContractRoundCommand With(OpenContractRoundCommand body, string kind, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Kind = kind, ContractId = id };
    }
}
