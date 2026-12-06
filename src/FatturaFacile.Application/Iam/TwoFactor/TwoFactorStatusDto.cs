// <copyright file="TwoFactorStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// The second factor status of the signed-in user.
/// </summary>
public sealed record TwoFactorStatusDto
{
    /// <summary>
    /// Gets a value indicating whether a second factor is enabled.
    /// </summary>
    public bool Enabled { get; init; }

    /// <summary>
    /// Gets the enabled methods ("totp").
    /// </summary>
    public IReadOnlyList<string> Methods { get; init; } = [];

    /// <summary>
    /// Gets a value indicating whether an authenticator was generated but not confirmed yet.
    /// </summary>
    public bool SetupPending { get; init; }

    /// <summary>
    /// Gets the instant the authenticator was confirmed.
    /// </summary>
    public DateTime? ConfirmedAt { get; init; }

    /// <summary>
    /// Gets the number of unused recovery codes.
    /// </summary>
    public int RecoveryCodesRemaining { get; init; }

    /// <summary>
    /// Gets the number of trusted devices.
    /// </summary>
    public int TrustedDevices { get; init; }

    /// <summary>
    /// Gets a value indicating whether the policy of the active tenant requires a second factor from the user.
    /// </summary>
    public bool RequiredByPolicy { get; init; }
}
