// <copyright file="PasskeyLoginResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// The account a passkey sign-in authenticated.
/// </summary>
/// <param name="UserId">The authenticated user.</param>
/// <param name="TenantId">The tenant to activate, when known.</param>
public sealed record PasskeyLoginResult(Guid UserId, Guid? TenantId);
