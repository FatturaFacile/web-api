// <copyright file="IWorkspaceOAuthGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Redeems authorisation codes and verifies the identity tokens.</summary>
public interface IWorkspaceOAuthGateway
{
    /// <summary>Redeems a code.</summary>
    /// <param name="exchange">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result, or null when the provider refuses, cannot be reached or cannot be trusted.</returns>
    public Task<WorkspaceOAuthResult?> ExchangeAsync(WorkspaceOAuthExchange exchange, CancellationToken cancellationToken);
}
