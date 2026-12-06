// <copyright file="IUserSessionRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sessions;

/// <summary>
/// Keeps the server-side record of the authenticated sessions: opened when an identity is issued (sign-in, token
/// refresh) and checked on every authenticated request.
/// </summary>
public interface IUserSessionRegistry
{
    /// <summary>
    /// Opens the session of a sign-in, or reuses the open session of the same client; enforces the concurrent session
    /// limit of the tenant policy by revoking the least recently used sessions.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="tenantId">The tenant whose policy governs the session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session identifier, to embed in the identity.</returns>
    public Task<Guid> OpenAsync(Guid userId, Guid? tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks a session and records its activity.
    /// </summary>
    /// <param name="sessionId">The session identifier carried by the request.</param>
    /// <param name="userId">The authenticated account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verdict.</returns>
    public Task<SessionValidation> ValidateAsync(Guid sessionId, Guid userId, CancellationToken cancellationToken);
}
