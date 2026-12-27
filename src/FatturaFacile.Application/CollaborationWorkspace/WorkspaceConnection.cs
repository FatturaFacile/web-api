// <copyright file="WorkspaceConnection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>What a chat client needs to reach a connected workspace.</summary>
/// <param name="Platform">The platform.</param>
/// <param name="WorkspaceId">The tenant, team or domain.</param>
/// <param name="Tokens">The secrets of the connection.</param>
public sealed record WorkspaceConnection(string Platform, string WorkspaceId, IReadOnlyDictionary<string, string> Tokens);
