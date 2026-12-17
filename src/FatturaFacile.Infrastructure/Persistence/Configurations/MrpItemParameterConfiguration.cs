// <copyright file="MrpItemParameterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MrpItemParameter"/>.</summary>
public sealed class MrpItemParameterConfiguration : IEntityTypeConfiguration<MrpItemParameter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MrpItemParameter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mrp_item_parameters");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.LotSizingRule).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.EoqQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.FixedDaysOfSupply);
        _ = builder.Property(e => e.ScrapPercentage).HasPrecision(7, 4);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.SupplierCountry).HasMaxLength(2);
        _ = builder.Property(e => e.CustomsClearanceDays);
        _ = builder.HasIndex(e => new { e.TenantId, e.ItemId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
