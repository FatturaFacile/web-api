// <copyright file="AccessDelegationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="AccessDelegation"/> (table "access_delegations").
/// </summary>
public sealed class AccessDelegationConfiguration : IEntityTypeConfiguration<AccessDelegation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AccessDelegation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("access_delegations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.DelegatorId).IsRequired();
        _ = builder.Property(d => d.DelegateId).IsRequired();
        _ = builder.Property(d => d.Role).HasMaxLength(50).IsRequired();
        _ = builder.Property(d => d.Reason).HasMaxLength(500);
        _ = builder.Property(d => d.StartsAt);
        _ = builder.Property(d => d.EndsAt);
        _ = builder.Property(d => d.RevokedAt);
        _ = builder.Ignore(d => d.Modules);
        _ = builder.Property<List<string>>("_modules")
            .HasColumnName("modules")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(d => d.DelegatorId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(d => d.DelegateId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(d => new { d.TenantId, d.DelegateId });
    }
}
