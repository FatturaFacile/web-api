// <copyright file="DeliveryNoteAdrSummaryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DeliveryNoteAdrSummary"/>.</summary>
public sealed class DeliveryNoteAdrSummaryConfiguration : IEntityTypeConfiguration<DeliveryNoteAdrSummary>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DeliveryNoteAdrSummary> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("delivery_note_adr_summaries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RestrictiveTunnelCode).HasMaxLength(12);
        _ = builder.Property(e => e.DeliveryNoteId);
        _ = builder.Property(e => e.Is1000PointsExempt);
        _ = builder.Property(e => e.HasMixedLoadingViolation);
        _ = builder.Property(e => e.CategoryBreakdownJson);
        _ = builder.Property(e => e.DriverAdrValid);
        _ = builder.Property(e => e.AdrValidationWarningsJson);
        _ = builder.Property(e => e.DriverCertificateId);
        _ = builder.Property(e => e.VehicleProfileId);
        _ = builder.Property(e => e.CalculatedAt);
        _ = builder.Property(e => e.TotalAdrPoints).HasPrecision(14, 3);
        _ = builder.HasIndex(e => new { e.TenantId, e.DeliveryNoteId });
    }
}
