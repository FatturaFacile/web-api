// <copyright file="CompleteSsoLoginCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Completes an OpenID Connect sign-in: redeems the authorization code and resolves the account.
/// </summary>
/// <param name="Code">The authorization code.</param>
/// <param name="State">The state returned by the provider.</param>
public sealed record CompleteSsoLoginCommand(string? Code, string? State) : ICommand<SsoLoginResult>, ITransactionalRequest;
