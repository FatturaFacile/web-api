// <copyright file="PayrollFrontierMunicipalityConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollFrontierMunicipality"/> to the payroll_frontier_municipalities table.</summary>
public sealed class PayrollFrontierMunicipalityConfiguration : IEntityTypeConfiguration<PayrollFrontierMunicipality>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollFrontierMunicipality> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_frontier_municipalities");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.IstatCode).HasMaxLength(6);
        _ = builder.Property(e => e.Name).HasMaxLength(120);
        _ = builder.Property(e => e.Province).HasMaxLength(2);
        _ = builder.Property(e => e.DistanceKm).HasPrecision(5, 1);
        _ = builder.Property(e => e.InBorderZone);
        _ = builder.Property(e => e.Verified);
        _ = builder.Property(e => e.Source).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.IstatCode });
        _ = builder.HasIndex(e => e.IstatCode);
    }
}
