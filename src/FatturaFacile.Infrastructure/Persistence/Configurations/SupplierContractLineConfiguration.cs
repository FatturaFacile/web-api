// <copyright file="SupplierContractLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of the items of the framework agreements.
/// </summary>
public sealed class SupplierContractLineConfiguration : IEntityTypeConfiguration<SupplierContractLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierContractLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_contract_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.SupplierContractId).IsRequired();
        _ = builder.Property(l => l.SupplierCatalogId);
        _ = builder.Property(l => l.Description).HasMaxLength(SupplierContractLine.DescriptionMaxLength).IsRequired();
        _ = builder.Property(l => l.Uom).HasMaxLength(SupplierContractLine.UomMaxLength).IsRequired();
        _ = builder.Property(l => l.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(l => l.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(l => l.CommittedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.ReleasedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.PriceValidFrom);
        _ = builder.Property(l => l.PriceValidTo);
        _ = builder.Ignore(l => l.RemainingQuantity);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SupplierContract>().WithMany().HasForeignKey(l => l.SupplierContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SupplierCatalog>().WithMany().HasForeignKey(l => l.SupplierCatalogId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(l => new { l.SupplierContractId, l.PriceValidFrom });
    }
}
