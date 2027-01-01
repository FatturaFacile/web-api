// <copyright file="AccountGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Iam;

/// <summary>
/// <see cref="IAccountGateway"/> over ASP.NET Core Identity and the password history table.
/// </summary>
/// <param name="users">The user manager.</param>
/// <param name="context">The database context.</param>
/// <param name="clock">The clock.</param>
public sealed class AccountGateway(UserManager<ApplicationUser> users, ApplicationDbContext context, IDateTimeProvider clock) : IAccountGateway
{
    /// <inheritdoc/>
    public Task<AccountInfo?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(email);
        return FindByEmailCoreAsync(email);
    }

    /// <inheritdoc/>
    public async Task<AccountInfo?> FindByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken).ConfigureAwait(false);
        return user is null ? null : ToInfo(user);
    }

    /// <inheritdoc />
    public async Task UnlockAsync(Guid userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (await users.FindByIdAsync(userId.ToString()).ConfigureAwait(false) is { } user)
        {
            _ = await users.ResetAccessFailedCountAsync(user).ConfigureAwait(false);
            _ = await users.SetLockoutEndDateAsync(user, lockoutEnd: null).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public Task<bool> CheckPasswordAsync(Guid userId, string password, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(password);
        return CheckPasswordCoreAsync(userId, password, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> WasUsedBeforeAsync(Guid userId, string password, int historyCount, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(password);
        return WasUsedBeforeCoreAsync(userId, password, historyCount, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PasswordSetResult> SetPasswordAsync(Guid userId, string newPassword, bool viaReset, int historyCount, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(newPassword);
        return SetPasswordCoreAsync(userId, newPassword, viaReset, historyCount, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task ConfirmEmailAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken).ConfigureAwait(false);
        if (user is not null)
        {
            user.EmailConfirmed = true;
            _ = await users.UpdateAsync(user).ConfigureAwait(false);
        }
    }

    private static bool Matches(IPasswordHasher<ApplicationUser> hasher, ApplicationUser user, string? hash, string password) =>
        !string.IsNullOrEmpty(hash)
        && hasher.VerifyHashedPassword(user, hash, password) != PasswordVerificationResult.Failed;

    private static AccountInfo ToInfo(ApplicationUser user) => new()
    {
        Id = user.Id,
        Email = user.Email ?? string.Empty,
        Name = user.Name,
        Locale = user.Locale,
        IsActive = user.IsActive && !user.IsDeleted,
        EmailConfirmed = user.EmailConfirmed,
        TwoFactorEnabled = user.TwoFactorEnabled,
        IsPlatformAdmin = user.IsPlatformAdmin,
        PreferredTenantId = user.ActiveTenantId,
        PasswordChangedAt = user.PasswordChangedAt,
    };

    private async Task<AccountInfo?> FindByEmailCoreAsync(string email)
    {
        var user = await users.FindByEmailAsync(email).ConfigureAwait(false);
        return user is { IsDeleted: false } ? ToInfo(user) : null;
    }

    private async Task<bool> CheckPasswordCoreAsync(Guid userId, string password, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken).ConfigureAwait(false);
        return user is not null && await users.CheckPasswordAsync(user, password).ConfigureAwait(false);
    }

    private async Task<bool> WasUsedBeforeCoreAsync(Guid userId, string password, int historyCount, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken).ConfigureAwait(false);
        if (user is null)
        {
            return false;
        }

        var hasher = users.PasswordHasher;
        if (Matches(hasher, user, user.PasswordHash, password))
        {
            return true;
        }

        if (historyCount <= 0)
        {
            return false;
        }

        var previous = await context.PasswordHistoryEntries
            .Where(h => h.UserId == userId)
            .OrderByDescending(h => h.CreatedAt)
            .Take(historyCount)
            .Select(h => h.PasswordHash)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return previous.Exists(hash => Matches(hasher, user, hash, password));
    }

    private async Task<PasswordSetResult> SetPasswordCoreAsync(Guid userId, string newPassword, bool viaReset, int historyCount, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken).ConfigureAwait(false);
        if (user is null)
        {
            return PasswordSetResult.Failure(["The account does not exist."]);
        }

        foreach (var validator in users.PasswordValidators)
        {
            var validation = await validator.ValidateAsync(users, user, newPassword).ConfigureAwait(false);
            if (!validation.Succeeded)
            {
                return PasswordSetResult.Failure(validation.Errors.Select(e => e.Description));
            }
        }

        var previousHash = user.PasswordHash;
        user.PasswordHash = users.PasswordHasher.HashPassword(user, newPassword);
        var now = clock.UtcNow;
        user.PasswordChangedAt = now;
        user.PasswordResetRequired = false;
        if (viaReset)
        {
            user.LastPasswordResetAt = now;
        }

        if (!string.IsNullOrEmpty(previousHash) && historyCount > 0)
        {
            _ = await context.PasswordHistoryEntries.AddAsync(new PasswordHistoryEntry(userId, previousHash), cancellationToken).ConfigureAwait(false);
        }

        _ = await users.UpdateSecurityStampAsync(user).ConfigureAwait(false);
        _ = await users.ResetAccessFailedCountAsync(user).ConfigureAwait(false);
        _ = await users.SetLockoutEndDateAsync(user, lockoutEnd: null).ConfigureAwait(false);
        return PasswordSetResult.Success;
    }
}
