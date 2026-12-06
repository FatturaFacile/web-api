// <copyright file="PasskeyChallenge.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// The options of a WebAuthn ceremony handed to the browser.
/// </summary>
/// <param name="CeremonyId">The ceremony identifier to send back when finishing.</param>
/// <param name="Options">The WebAuthn options (JSON).</param>
public sealed record PasskeyChallenge(Guid CeremonyId, JsonElement Options);
