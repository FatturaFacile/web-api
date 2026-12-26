// <copyright file="IWorkflowDefinitionHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows;

/// <summary>The version history of the workflow codes of the current company.</summary>
public interface IWorkflowDefinitionHistory
{
    /// <summary>Gets the highest version a code has had, deleted definitions included.</summary>
    /// <param name="code">The workflow code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The version, or 0 for a new code.</returns>
    public Task<int> LatestVersionAsync(string code, CancellationToken cancellationToken);
}
