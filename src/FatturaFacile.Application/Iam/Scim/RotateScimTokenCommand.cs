// <copyright file="RotateScimTokenCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Issues a new SCIM bearer token for the active tenant and revokes the previous ones.
/// </summary>
/// <param name="ExpiresInDays">The lifetime in days (1 to 730), or <see langword="null"/> for a token without expiry.</param>
public sealed record RotateScimTokenCommand(int? ExpiresInDays) : ICommand<ScimTokenSecretDto>, ITransactionalRequest;
