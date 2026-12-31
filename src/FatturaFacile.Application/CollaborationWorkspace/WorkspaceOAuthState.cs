// <copyright file="WorkspaceOAuthState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>What an anti CSRF state is bound to.</summary>
/// <param name="TenantId">The company.</param>
/// <param name="UserId">The member.</param>
/// <param name="Platform">The platform.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="Nonce">The value the identity token must repeat.</param>
public sealed record WorkspaceOAuthState(Guid TenantId, Guid UserId, string Platform, string Purpose, string Nonce);
