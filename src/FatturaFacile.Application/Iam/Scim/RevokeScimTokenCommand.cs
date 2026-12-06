// <copyright file="RevokeScimTokenCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Revokes the active SCIM bearer tokens of the active tenant. The result is the number of revoked tokens.
/// </summary>
public sealed record RevokeScimTokenCommand : ICommand<int>, ITransactionalRequest;
