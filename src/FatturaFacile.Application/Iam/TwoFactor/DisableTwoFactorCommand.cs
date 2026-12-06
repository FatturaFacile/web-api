// <copyright file="DisableTwoFactorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Disables the second factor of the signed-in user; a TOTP or recovery code proves possession.
/// </summary>
/// <param name="Code">The TOTP code.</param>
/// <param name="RecoveryCode">The recovery code.</param>
public sealed record DisableTwoFactorCommand(string? Code, string? RecoveryCode) : ICommand<TwoFactorStatusDto>, ITransactionalRequest;
