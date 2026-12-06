// <copyright file="PasskeyUser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// The user a passkey is registered for.
/// </summary>
/// <param name="Id">The user identifier (the WebAuthn user handle).</param>
/// <param name="Name">The sign-in name (e-mail).</param>
/// <param name="DisplayName">The display name.</param>
public sealed record PasskeyUser(Guid Id, string Name, string DisplayName);
