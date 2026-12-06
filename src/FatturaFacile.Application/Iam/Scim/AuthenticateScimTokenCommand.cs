// <copyright file="AuthenticateScimTokenCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Resolves a SCIM bearer token to its tenant and records its use. The result is <see langword="null"/> when the
/// token is unknown, revoked or expired.
/// </summary>
/// <param name="Token">The plain bearer token.</param>
public sealed record AuthenticateScimTokenCommand(string? Token) : ICommand<ScimPrincipal?>, ITransactionalRequest;
