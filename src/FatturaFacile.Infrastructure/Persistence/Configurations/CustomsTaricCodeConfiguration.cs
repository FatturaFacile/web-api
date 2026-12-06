// <copyright file="CustomsTaricCodeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CustomsTaricCode"/> to "customs_taric_codes". The table has a tenant column that is never used:
/// the rows are shared by every tenant.
/// </summary>
public sealed class CustomsTaricCodeConfiguration : IEntityTypeConfiguration<CustomsTaricCode>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsTaricCode> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_taric_codes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.Code).HasMaxLength(10).IsRequired();
        _ = builder.Property(c => c.Level).HasMaxLength(10).IsRequired();
        _ = builder.Property(c => c.Chapter).HasMaxLength(2).IsRequired();
        _ = builder.Ignore(c => c.Description);
        _ = builder.Property<string>("_descriptionJson").HasColumnName("description").IsRequired();
        _ = builder.Property(c => c.SupplementaryUnit).HasMaxLength(CustomsTaricCode.SupplementaryUnitMaxLength);
        _ = builder.Property(c => c.DutyRateNotes);
        _ = builder.Property(c => c.IsActive);
        _ = builder.Property(c => c.ValidFrom);
        _ = builder.Property(c => c.ValidTo);
        _ = builder.Property(c => c.DutyRatePercent).HasPrecision(9, 4);
        _ = builder.Property(c => c.DutySpecificAmount).HasPrecision(18, 4);
        _ = builder.Property(c => c.DutySpecificCurrency).HasMaxLength(3);
        _ = builder.Property(c => c.DutySpecificUnit).HasMaxLength(CustomsTaricCode.DutyUnitMaxLength);
        _ = builder.Ignore(c => c.Measures);
        _ = builder.Property<List<TaricMeasure>>("_measures")
            .HasColumnName("measures_json")
            .HasConversion(CatalogJsonConversions.TaricMeasuresConverter, CatalogJsonConversions.TaricMeasuresComparer);
        _ = builder.Property(c => c.Source).HasMaxLength(255);
        _ = builder.Property(c => c.ImportedAt);

        _ = builder.HasIndex(c => c.Code).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(c => c.Level);
        _ = builder.HasIndex(c => c.Chapter);
    }
}
