// <copyright file="CompleteOAuthCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Finishes a consent.</summary>
/// <param name="Platform">The route segment of the platform.</param>
/// <param name="Input">The code, state and purpose.</param>
public sealed record CompleteOAuthCommand(string Platform, WorkspaceOAuthInput Input) : ICommand<OAuthCompletionDto>;
