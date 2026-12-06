// <copyright file="PasskeyLoginCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Completes a passkey sign-in ceremony. It is deliberately not transactional: the failure audit entry must survive
/// the exception.
/// </summary>
/// <param name="CeremonyId">The ceremony identifier.</param>
/// <param name="Credential">The assertion produced by the browser.</param>
/// <param name="TenantId">The tenant to open, or <see langword="null"/> for the preferred one.</param>
public sealed record PasskeyLoginCommand(Guid? CeremonyId, JsonElement Credential, Guid? TenantId) : ICommand<PasskeyLoginResult>;
