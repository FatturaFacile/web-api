// <copyright file="GelatoShowcaseActiveFlavorConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ArtisanalGelato;

/// <summary>Maps <see cref="GelatoShowcaseActiveFlavor"/> to the gelato_showcase_active_flavors table.</summary>
public sealed class GelatoShowcaseActiveFlavorConfiguration : IEntityTypeConfiguration<GelatoShowcaseActiveFlavor>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GelatoShowcaseActiveFlavor> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gelato_showcase_active_flavors");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LocationId);
        _ = builder.Property(e => e.LocationKey).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.SlotNumber);
        _ = builder.Property(e => e.RecipeId);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.LocationKey, e.SlotNumber });
    }
}
