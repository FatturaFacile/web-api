// <copyright file="EtimCategoryMappingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierCatalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierCatalogs;

/// <summary>
/// Mapping of <see cref="EtimCategoryMapping"/>.
/// </summary>
public sealed class EtimCategoryMappingConfiguration : IEntityTypeConfiguration<EtimCategoryMapping>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EtimCategoryMapping> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sc_etim_mappings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EtimClassCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.EtimVersion).HasMaxLength(10);
        _ = builder.HasIndex(e => new { e.TenantId, e.EtimClassCode });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
