// <copyright file="TwoFactorState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// The second factor state of an account.
/// </summary>
/// <param name="Enabled">Whether a second factor is enabled.</param>
/// <param name="SetupPending">Whether an authenticator was generated but not confirmed yet.</param>
/// <param name="ConfirmedAt">The instant the authenticator was confirmed (UTC).</param>
/// <param name="RecoveryCodesRemaining">The number of unused recovery codes.</param>
public sealed record TwoFactorState(bool Enabled, bool SetupPending, DateTime? ConfirmedAt, int RecoveryCodesRemaining);
