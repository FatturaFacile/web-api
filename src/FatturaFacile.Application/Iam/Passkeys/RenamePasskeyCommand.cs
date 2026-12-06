// <copyright file="RenamePasskeyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Renames a passkey of the signed-in user.
/// </summary>
/// <param name="Id">The passkey identifier.</param>
/// <param name="Name">The new name.</param>
public sealed record RenamePasskeyCommand(Guid Id, string? Name) : ICommand<PasskeyDto>, ITransactionalRequest;
