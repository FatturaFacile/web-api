// <copyright file="TwoFactorStatusReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Assembles the <see cref="TwoFactorStatusDto"/> of a user.
/// </summary>
/// <param name="twoFactor">The second factor gateway.</param>
/// <param name="devices">The trusted device repository.</param>
/// <param name="requirement">The policy requirement.</param>
/// <param name="clock">The clock.</param>
public sealed class TwoFactorStatusReader(
    ITwoFactorGateway twoFactor,
    IRepository<TrustedDevice> devices,
    TwoFactorRequirement requirement,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The identifier of the authenticator app method.
    /// </summary>
    public const string TotpMethod = "totp";

    /// <summary>
    /// Reads the status of a user.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status.</returns>
    public async Task<TwoFactorStatusDto> ReadAsync(Guid userId, CancellationToken cancellationToken)
    {
        var state = await twoFactor.GetStateAsync(userId, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var trusted = await devices.CountAsync(d => d.UserId == userId && d.ExpiresAt > now, cancellationToken).ConfigureAwait(false);
        return new TwoFactorStatusDto
        {
            Enabled = state.Enabled,
            Methods = state.Enabled ? [TotpMethod] : [],
            SetupPending = state.SetupPending,
            ConfirmedAt = state.ConfirmedAt,
            RecoveryCodesRemaining = state.RecoveryCodesRemaining,
            TrustedDevices = trusted,
            RequiredByPolicy = await requirement.IsRequiredAsync(userId, cancellationToken).ConfigureAwait(false),
        };
    }
}
