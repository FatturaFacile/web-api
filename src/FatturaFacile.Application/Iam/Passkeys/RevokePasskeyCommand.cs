// <copyright file="RevokePasskeyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Revokes a passkey of the signed-in user.
/// </summary>
/// <param name="Id">The passkey identifier.</param>
public sealed record RevokePasskeyCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
