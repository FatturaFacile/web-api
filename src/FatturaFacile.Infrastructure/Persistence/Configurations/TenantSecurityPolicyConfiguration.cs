// <copyright file="TenantSecurityPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="TenantSecurityPolicy"/> (table "tenant_security_policies").
/// </summary>
public sealed class TenantSecurityPolicyConfiguration : IEntityTypeConfiguration<TenantSecurityPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TenantSecurityPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tenant_security_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.PasswordMinLength);
        _ = builder.Property(p => p.PasswordRequireMixedCase);
        _ = builder.Property(p => p.PasswordRequireNumbers);
        _ = builder.Property(p => p.PasswordRequireSymbols);
        _ = builder.Property(p => p.PasswordHistoryCount);
        _ = builder.Property(p => p.PasswordMaxAgeDays);
        _ = builder.Property(p => p.PasswordCheckBreached);
        _ = builder.Property(p => p.LockoutMaxAttempts);
        _ = builder.Property(p => p.LockoutMinutes);
        _ = builder.Property(p => p.LockoutBackoff);
        _ = builder.Property(p => p.LockoutMaxMinutes);
        _ = builder.Property(p => p.SessionIdleTimeoutMinutes);
        _ = builder.Property(p => p.MaxConcurrentSessions);
        _ = builder.Property(p => p.SessionAbsoluteTimeoutHours);
        _ = builder.Property(p => p.MfaGracePeriodHours);
        _ = builder.Property(p => p.SsoOnly);
        _ = builder.Ignore(p => p.TwoFactorRoles);
        _ = builder.Ignore(p => p.AllowedMfaMethods);
        _ = builder.Ignore(p => p.AllowedCountriesIso);
        _ = builder.Ignore(p => p.AllowedIpCidrs);
        _ = builder.Ignore(p => p.Values);
        MapList(builder, "_twoFactorRoles", "two_factor_roles");
        MapList(builder, "_allowedMfaMethods", "allowed_mfa_methods");
        MapList(builder, "_allowedCountries", "allowed_countries_iso");
        MapList(builder, "_allowedIpCidrs", "allowed_ip_cidrs");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => p.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
    }

    private static void MapList(EntityTypeBuilder<TenantSecurityPolicy> builder, string field, string column) =>
        builder.Property<List<string>>(field)
            .HasColumnName(column)
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
}
