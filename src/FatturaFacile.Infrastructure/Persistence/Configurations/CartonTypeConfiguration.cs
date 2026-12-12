// <copyright file="CartonTypeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CartonType"/> to the Laravel table "wms_carton_types".
/// </summary>
public sealed class CartonTypeConfiguration : IEntityTypeConfiguration<CartonType>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CartonType> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_carton_types");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Code).HasMaxLength(CartonType.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(CartonType.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.LengthCm).HasPrecision(8, 2);
        _ = builder.Property(e => e.WidthCm).HasPrecision(8, 2);
        _ = builder.Property(e => e.HeightCm).HasPrecision(8, 2);
        _ = builder.Property(e => e.TareWeightKg).HasPrecision(10, 3);
        _ = builder.Property(e => e.MaxWeightKg).HasPrecision(10, 3);
        _ = builder.Property(e => e.UnitCost).HasPrecision(12, 4);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
