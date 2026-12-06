// <copyright file="IdentityTables.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence;

/// <summary>
/// Maps the ASP.NET Core Identity tables to the snake_case schema; the Identity roles get an "identity_" prefix so
/// the RBAC "roles" table of the platform keeps its Laravel name.
/// </summary>
public static class IdentityTables
{
    /// <summary>
    /// Configures the Identity tables and the profile columns of <see cref="ApplicationUser"/>.
    /// </summary>
    /// <param name="builder">The model builder.</param>
    public static void Configure(ModelBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.Entity<ApplicationUser>(user =>
        {
            _ = user.ToTable("users");
            _ = user.Property(u => u.Id).ValueGeneratedNever();
            _ = user.Property(u => u.Name).HasMaxLength(255).IsRequired();
            _ = user.Property(u => u.FirstName).HasMaxLength(255);
            _ = user.Property(u => u.LastName).HasMaxLength(255);
            _ = user.Property(u => u.Locale).HasMaxLength(10).IsRequired();
            _ = user.Property(u => u.IsActive);
            _ = user.Property(u => u.IsPlatformAdmin);
            _ = user.Property(u => u.ActiveTenantId);
            _ = user.Property(u => u.PasswordChangedAt);
            _ = user.Property(u => u.PasswordResetRequired);
            _ = user.Property(u => u.LastPasswordResetAt);
            _ = user.Property(u => u.TwoFactorConfirmedAt);
            _ = user.Property(u => u.TwoFactorEmailConfirmedAt);
            _ = user.Property(u => u.TwoFactorSmsPhoneProtected).HasColumnName("two_factor_sms_phone").HasMaxLength(1024);
            _ = user.Property(u => u.TwoFactorSmsConfirmedAt);
            _ = user.Property(u => u.CreatedAt);
            _ = user.Property(u => u.CreatedBy);
            _ = user.Property(u => u.UpdatedAt);
            _ = user.Property(u => u.UpdatedBy);
            _ = user.Property(u => u.DeletedAt);
            _ = user.Property(u => u.DeletedBy);
            _ = user.HasIndex(u => u.NormalizedEmail).IsUnique().HasFilter("deleted_at IS NULL");
        });

        _ = builder.Entity<IdentityRole<Guid>>().ToTable("identity_roles");
        _ = builder.Entity<IdentityUserRole<Guid>>().ToTable("identity_user_roles");
        _ = builder.Entity<IdentityRoleClaim<Guid>>().ToTable("identity_role_claims");
        _ = builder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims");
        _ = builder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins");
        _ = builder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens");
        _ = builder.Entity<IdentityUserPasskey<Guid>>(passkey =>
        {
            _ = passkey.ToTable("user_passkeys");
            _ = passkey.HasKey(p => p.CredentialId);
            _ = passkey.Property(p => p.CredentialId).HasMaxLength(1024);
        });
    }
}
