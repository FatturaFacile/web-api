// <copyright file="RevokeCurrentSessionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Sessions;

/// <summary>
/// Revokes the server-side session the request was authenticated with (sign-out).
/// </summary>
public sealed record RevokeCurrentSessionCommand : ICommand<bool>, ITransactionalRequest;
