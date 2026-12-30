// <copyright file="AssociationDataAssetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationDataAsset"/> to the assoc_data_assets table.
/// </summary>
public sealed class AssociationDataAssetConfiguration : IEntityTypeConfiguration<AssociationDataAsset>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationDataAsset> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_data_assets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Location).HasMaxLength(255);
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.Owner).HasMaxLength(255);
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
