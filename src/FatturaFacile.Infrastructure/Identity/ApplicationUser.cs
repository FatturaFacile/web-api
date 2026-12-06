// <copyright file="ApplicationUser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;
using Microsoft.AspNetCore.Identity;

namespace FatturaFacile.Infrastructure.Identity;

/// <summary>
/// The account of a person (table "users"): ASP.NET Core Identity user with a UUIDv7 key, the profile fields of the
/// Laravel "users" table, audit stamps and soft delete.
/// </summary>
public sealed class ApplicationUser : IdentityUser<Guid>, IEntity, IAuditableEntity, ISoftDeletable
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationUser"/> class with a new UUIDv7 identifier.
    /// </summary>
    public ApplicationUser()
    {
        Id = Guid.CreateVersion7();
        SecurityStamp = Guid.NewGuid().ToString("N");
    }

    /// <summary>
    /// Gets or sets the display name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the first name.
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// Gets or sets the last name.
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// Gets or sets the preferred locale, "it" by default.
    /// </summary>
    public string Locale { get; set; } = "it";

    /// <summary>
    /// Gets or sets a value indicating whether the account is active; inactive accounts are refused.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether the user is a platform administrator.
    /// </summary>
    public bool IsPlatformAdmin { get; set; }

    /// <summary>
    /// Gets or sets the tenant the user switched to last.
    /// </summary>
    public Guid? ActiveTenantId { get; set; }

    /// <summary>
    /// Gets or sets the instant the password was last changed (UTC); drives the password expiry of the security policy.
    /// </summary>
    public DateTime? PasswordChangedAt { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the user must choose a new password at the next sign-in.
    /// </summary>
    public bool PasswordResetRequired { get; set; }

    /// <summary>
    /// Gets or sets the instant the password was last reset through the "forgot password" flow (UTC).
    /// </summary>
    public DateTime? LastPasswordResetAt { get; set; }

    /// <summary>
    /// Gets or sets the instant the TOTP authenticator was confirmed (UTC).
    /// </summary>
    public DateTime? TwoFactorConfirmedAt { get; set; }

    /// <summary>
    /// Gets or sets when the e-mail one-time code factor was confirmed.
    /// </summary>
    public DateTime? TwoFactorEmailConfirmedAt { get; set; }

    /// <summary>
    /// Gets or sets the SMS phone number, protected with Data Protection (confirmed or pending).
    /// </summary>
    public string? TwoFactorSmsPhoneProtected { get; set; }

    /// <summary>
    /// Gets or sets when the SMS one-time code factor was confirmed.
    /// </summary>
    public DateTime? TwoFactorSmsConfirmedAt { get; set; }

    /// <inheritdoc/>
    public DateTime? CreatedAt { get; private set; }

    /// <inheritdoc/>
    public Guid? CreatedBy { get; private set; }

    /// <inheritdoc/>
    public DateTime? UpdatedAt { get; private set; }

    /// <inheritdoc/>
    public Guid? UpdatedBy { get; private set; }

    /// <inheritdoc/>
    public DateTime? DeletedAt { get; private set; }

    /// <inheritdoc/>
    public Guid? DeletedBy { get; private set; }

    /// <inheritdoc/>
    public bool IsDeleted => DeletedAt is not null;

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }

    /// <inheritdoc/>
    public void StampCreated(DateTime at, Guid? by)
    {
        CreatedAt = at;
        CreatedBy = by;
        UpdatedAt = at;
        UpdatedBy = by;
    }

    /// <inheritdoc/>
    public void StampUpdated(DateTime at, Guid? by)
    {
        UpdatedAt = at;
        UpdatedBy = by;
    }

    /// <inheritdoc/>
    public void MarkDeleted(DateTime at, Guid? by)
    {
        DeletedAt = at;
        DeletedBy = by;
    }

    /// <inheritdoc/>
    public void Restore()
    {
        DeletedAt = null;
        DeletedBy = null;
    }
}
