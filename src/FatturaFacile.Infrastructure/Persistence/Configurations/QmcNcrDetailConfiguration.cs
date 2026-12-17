// <copyright file="QmcNcrDetailConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcNcrDetail"/>.</summary>
public sealed class QmcNcrDetailConfiguration : IEntityTypeConfiguration<QmcNcrDetail>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcNcrDetail> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_ncr_details");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.NcrId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.LotNumber).HasMaxLength(80);
        _ = builder.Property(e => e.QuantityAffected).HasPrecision(18, 6);
        _ = builder.Property(e => e.QuantityDefective).HasPrecision(18, 6);
        _ = builder.Property(e => e.DefectCode).HasMaxLength(60);
        _ = builder.Property(e => e.ContainmentDisposition).HasMaxLength(30);
        _ = builder.Property(e => e.ContainmentAppliedAt);
        _ = builder.Property(e => e.EstimatedCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.ActualCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.ExtendedStatus).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.InspectionId);
        _ = builder.HasIndex(e => e.NcrId).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ExtendedStatus });
    }
}
