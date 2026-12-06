// <copyright file="FactorAccountGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Iam.Challenge;

/// <summary>
/// <see cref="IFactorAccountGateway"/> over the Identity store: the e-mail and SMS factor columns live on the user.
/// </summary>
/// <param name="users">The Identity user manager.</param>
/// <param name="context">The database context.</param>
/// <param name="protector">The secret protector (the phone number is stored protected).</param>
/// <param name="clock">The clock.</param>
public sealed class FactorAccountGateway(UserManager<ApplicationUser> users, ApplicationDbContext context, ISecretProtector protector, IDateTimeProvider clock) : IFactorAccountGateway
{
    /// <inheritdoc/>
    public async Task<FactorProfile?> FindAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken).ConfigureAwait(false);
        return user is { IsDeleted: false } ? ToProfile(user) : null;
    }

    /// <inheritdoc/>
    public Task<FactorProfile?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(email);
        return FindByEmailCoreAsync(email);
    }

    /// <inheritdoc/>
    public async Task StartSmsEnrolmentAsync(Guid userId, string phoneNumber, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);
        var user = await RequireAsync(userId, cancellationToken).ConfigureAwait(false);
        user.TwoFactorSmsPhoneProtected = protector.Protect(phoneNumber.Trim());
        user.TwoFactorSmsConfirmedAt = null;
        _ = await users.UpdateAsync(user).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task ConfirmAsync(Guid userId, string method, CancellationToken cancellationToken)
    {
        var user = await RequireAsync(userId, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        if (string.Equals(method, FactorMethods.Email, StringComparison.Ordinal))
        {
            user.TwoFactorEmailConfirmedAt = now;
        }
        else
        {
            user.TwoFactorSmsConfirmedAt = now;
        }

        _ = await users.UpdateAsync(user).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task RemoveAsync(Guid userId, string method, CancellationToken cancellationToken)
    {
        var user = await RequireAsync(userId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(method, FactorMethods.Email, StringComparison.Ordinal))
        {
            user.TwoFactorEmailConfirmedAt = null;
        }
        else
        {
            user.TwoFactorSmsConfirmedAt = null;
            user.TwoFactorSmsPhoneProtected = null;
        }

        _ = await users.UpdateAsync(user).ConfigureAwait(false);
    }

    private async Task<FactorProfile?> FindByEmailCoreAsync(string email)
    {
        var user = await users.FindByEmailAsync(email).ConfigureAwait(false);
        return user is { IsDeleted: false } ? ToProfile(user) : null;
    }

    private async Task<ApplicationUser> RequireAsync(Guid userId, CancellationToken cancellationToken) =>
        await context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"The account {userId} does not exist.");

    private FactorProfile ToProfile(ApplicationUser user) => new()
    {
        Id = user.Id,
        Email = user.Email ?? string.Empty,
        Name = user.Name,
        Locale = user.Locale,
        IsActive = user.IsActive,
        EmailConfirmed = user.EmailConfirmed,
        IsLockedOut = user.LockoutEnd is { } end && end > new DateTimeOffset(clock.UtcNow),
        TotpEnabled = user.TwoFactorEnabled,
        EmailFactorEnabled = user.TwoFactorEmailConfirmedAt is not null,
        SmsPhone = string.IsNullOrEmpty(user.TwoFactorSmsPhoneProtected) ? null : protector.Unprotect(user.TwoFactorSmsPhoneProtected),
        SmsFactorEnabled = user.TwoFactorSmsConfirmedAt is not null && !string.IsNullOrEmpty(user.TwoFactorSmsPhoneProtected),
        PreferredTenantId = user.ActiveTenantId,
    };
}
