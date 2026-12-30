// <copyright file="IGovSodRuleCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The codes a company has ever used for segregation rules: a deleted rule keeps its code.</summary>
public interface IGovSodRuleCodes
{
    /// <summary>Lists the codes of the active company, deleted rules included.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The codes.</returns>
    public Task<IReadOnlyList<string>> ListAsync(CancellationToken cancellationToken);
}
