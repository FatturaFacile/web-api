// <copyright file="RegisterPasskeyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Completes the registration ceremony and stores the new passkey.
/// </summary>
/// <param name="CeremonyId">The ceremony identifier.</param>
/// <param name="Name">The user chosen name.</param>
/// <param name="Credential">The credential produced by the browser.</param>
public sealed record RegisterPasskeyCommand(Guid? CeremonyId, string? Name, JsonElement Credential)
    : ICommand<RegisteredPasskeyDto>, ITransactionalRequest;
