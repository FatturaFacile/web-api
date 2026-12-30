// <copyright file="WorkspaceOAuthExchange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>An authorisation code to redeem.</summary>
/// <param name="Platform">The platform.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="Code">The code.</param>
/// <param name="Nonce">The value the identity token must repeat.</param>
public sealed record WorkspaceOAuthExchange(string Platform, string Purpose, string Code, string Nonce);
