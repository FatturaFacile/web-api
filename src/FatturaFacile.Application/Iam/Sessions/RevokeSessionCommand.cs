// <copyright file="RevokeSessionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Sessions;

/// <summary>
/// Revokes one session of the signed-in user.
/// </summary>
/// <param name="Id">The session identifier.</param>
/// <param name="Kind">The expected kind ("session" or "token"), or <see langword="null"/> to match any kind.</param>
public sealed record RevokeSessionCommand(Guid Id, string? Kind) : ICommand<bool>, ITransactionalRequest;
