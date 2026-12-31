// <copyright file="CustomsWarehouseAuthorizationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.BondedWarehouses;

/// <summary>
/// Mapping of <see cref="CustomsWarehouseAuthorization"/>.
/// </summary>
public sealed class CustomsWarehouseAuthorizationConfiguration : IEntityTypeConfiguration<CustomsWarehouseAuthorization>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsWarehouseAuthorization> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_warehouse_authorizations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AuthorizationCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.CustomsOfficeCode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.RegimeType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.WarehouseSubtype).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CguGuaranteeReference).HasMaxLength(80);
        _ = builder.Property(e => e.CguMaxCeilingAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.CguUtilizedAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.AeoCertificateNumber).HasMaxLength(60);
        _ = builder.Property(e => e.AeoStatus).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Revision).IsConcurrencyToken();
        _ = builder.Ignore(e => e.AvailablePlafond);
        _ = builder.Ignore(e => e.UtilizationPercent);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.AuthorizationCode }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
