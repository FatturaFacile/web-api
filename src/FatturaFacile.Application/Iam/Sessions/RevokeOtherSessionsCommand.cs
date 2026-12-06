// <copyright file="RevokeOtherSessionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Sessions;

/// <summary>
/// Revokes every session of the signed-in user except the current one; the answer is the number revoked.
/// </summary>
/// <param name="CurrentPassword">The current password of the user.</param>
public sealed record RevokeOtherSessionsCommand(string? CurrentPassword) : ICommand<int>, ITransactionalRequest;
