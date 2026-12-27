// <copyright file="BuildOAuthAuthorizeUrlCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Starts a consent.</summary>
/// <param name="Platform">The route segment of the platform.</param>
/// <param name="Purpose">The purpose.</param>
public sealed record BuildOAuthAuthorizeUrlCommand(string Platform, string? Purpose) : ICommand<OAuthAuthorizeUrlDto>;
