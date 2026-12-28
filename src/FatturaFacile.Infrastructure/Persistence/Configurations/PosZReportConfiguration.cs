// <copyright file="PosZReportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="PosZReport"/>. Numbers stay taken forever: no index skips deleted rows.</summary>
public sealed class PosZReportConfiguration : IEntityTypeConfiguration<PosZReport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PosZReport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pos_z_reports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.PosSessionId);
        _ = builder.Property(e => e.PosTerminalId);
        _ = builder.Property(e => e.SequenceNumber);
        _ = builder.Property(e => e.ReportNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.PayloadJson).IsRequired();
        _ = builder.Property(e => e.ContentHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.PreviousHash).HasMaxLength(64);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.GeneratedBy);
        _ = builder.Property(e => e.GeneratedAt);
        _ = builder.HasIndex(e => new { e.PosTerminalId, e.SequenceNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.ReportNumber });
        _ = builder.HasIndex(e => e.PosSessionId).IsUnique();
    }
}
