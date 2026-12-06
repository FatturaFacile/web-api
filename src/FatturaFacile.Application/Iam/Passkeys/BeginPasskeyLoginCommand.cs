// <copyright file="BeginPasskeyLoginCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Starts an anonymous passkey sign-in ceremony.
/// </summary>
public sealed record BeginPasskeyLoginCommand : ICommand<PasskeyChallenge>;
