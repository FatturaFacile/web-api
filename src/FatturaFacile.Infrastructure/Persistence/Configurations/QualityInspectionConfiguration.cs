// <copyright file="QualityInspectionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityInspection"/>.</summary>
public sealed class QualityInspectionConfiguration : IEntityTypeConfiguration<QualityInspection>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<QualityInspection> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_inspections");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Number).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ControlPlanId);
        _ = builder.Property(e => e.PlanVersion);
        _ = builder.Property(e => e.TriggerStage).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SourceType).HasMaxLength(60);
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.SourceReference).HasMaxLength(120);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.LotId);
        _ = builder.Property(e => e.LotCode).HasMaxLength(100);
        _ = builder.Property(e => e.SerialNumber).HasMaxLength(80);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.InspectorId);
        _ = builder.Property(e => e.LotQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.SampleSize);
        _ = builder.Property(e => e.AcceptNumber);
        _ = builder.Property(e => e.RejectNumber);
        _ = builder.Property(e => e.InspectedAt);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Result).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ConcessionNotes).HasMaxLength(2000);
        _ = builder.Property(e => e.ConcededBy);
        _ = builder.Property(e => e.BlocksRelease);
        _ = builder.Property(e => e.NonconformityId);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceType, e.SourceId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ControlPlanId });
    }
}
