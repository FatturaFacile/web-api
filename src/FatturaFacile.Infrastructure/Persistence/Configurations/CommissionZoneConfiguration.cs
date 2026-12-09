// <copyright file="CommissionZoneConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CommissionZone"/> to the Laravel table "agc_zones".
/// </summary>
public sealed class CommissionZoneConfiguration : IEntityTypeConfiguration<CommissionZone>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CommissionZone> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("agc_zones");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(CommissionZone.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(CommissionZone.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Country).HasMaxLength(CommissionZone.CountryLength);
        _ = builder.Property(e => e.Regions).HasJsonListConversion();
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
