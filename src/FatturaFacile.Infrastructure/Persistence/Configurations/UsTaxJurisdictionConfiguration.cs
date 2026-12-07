// <copyright file="UsTaxJurisdictionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="UsTaxJurisdiction"/> to the Laravel table "us_tax_jurisdictions": one row per code and tenant among the live jurisdictions.
/// </summary>
public sealed class UsTaxJurisdictionConfiguration : IEntityTypeConfiguration<UsTaxJurisdiction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UsTaxJurisdiction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("us_tax_jurisdictions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(UsTaxJurisdiction.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(UsTaxJurisdiction.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.State).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Level).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.County).HasMaxLength(UsTaxJurisdiction.LocatorMaxLength);
        _ = builder.Property(e => e.City).HasMaxLength(UsTaxJurisdiction.LocatorMaxLength);
        _ = builder.Property(e => e.ZipPrefix).HasMaxLength(UsTaxJurisdiction.ZipPrefixMaxLength);
        _ = builder.Property(e => e.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.State });
    }
}
