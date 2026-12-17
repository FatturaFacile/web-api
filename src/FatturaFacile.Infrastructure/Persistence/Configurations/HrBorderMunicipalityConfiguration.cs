// <copyright file="HrBorderMunicipalityConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BorderMunicipality"/>.</summary>
public sealed class HrBorderMunicipalityConfiguration : IEntityTypeConfiguration<BorderMunicipality>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BorderMunicipality> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_border_municipalities");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.IstatCode).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.MunicipalityName).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.ProvinceCode).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.CantonCode).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.IsWithin20Km);
        _ = builder.Property(e => e.AgreementListVersion).HasMaxLength(32).IsRequired();
        _ = builder.HasIndex(e => e.IstatCode).IsUnique();
        _ = builder.HasIndex(e => e.MunicipalityName);
    }
}
