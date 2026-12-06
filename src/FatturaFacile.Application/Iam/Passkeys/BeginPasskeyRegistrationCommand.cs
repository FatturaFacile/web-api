// <copyright file="BeginPasskeyRegistrationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Starts the registration ceremony of a passkey for the signed-in user.
/// </summary>
public sealed record BeginPasskeyRegistrationCommand : ICommand<PasskeyChallenge>;
