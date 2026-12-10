// <copyright file="TenantAccessRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TenantAccessRequest"/> to "tenant_access_requests".
/// </summary>
public sealed class TenantAccessRequestConfiguration : IEntityTypeConfiguration<TenantAccessRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TenantAccessRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tenant_access_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(r => r.UserId).IsRequired();
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.RequestedCompanyName).HasMaxLength(255).IsRequired();
        _ = builder.Property(r => r.RequestedTaxId).HasMaxLength(64).IsRequired();
        _ = builder.Property(r => r.RequestedCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(r => r.Status).HasMaxLength(20).IsRequired().HasDefaultValue(TenantAccessRequestStatuses.Pending);
        _ = builder.Property(r => r.DecidedBy);
        _ = builder.Property(r => r.DecidedAt);
        _ = builder.Property(r => r.RejectionReason).HasMaxLength(500);
        _ = builder.Ignore(r => r.IsPending);
        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(r => r.DecidedBy).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(r => new { r.Status, r.CreatedAt });
        _ = builder.HasIndex(r => r.UserId);
    }
}
