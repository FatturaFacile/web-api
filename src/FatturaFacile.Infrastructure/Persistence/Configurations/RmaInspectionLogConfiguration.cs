// <copyright file="RmaInspectionLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RmaEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RmaInspectionLog"/> to the table "rma_engine_inspection_logs".
/// </summary>
public sealed class RmaInspectionLogConfiguration : IEntityTypeConfiguration<RmaInspectionLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RmaInspectionLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rma_engine_inspection_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.RmaId);
        _ = builder.Property(l => l.RmaLineId);
        _ = builder.Property(l => l.Action).HasMaxLength(RmaInspectionLog.CodeMaxLength).IsRequired();
        _ = builder.Property(l => l.Source).HasMaxLength(RmaInspectionLog.CodeMaxLength).IsRequired();
        _ = builder.Property(l => l.Quantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.Disposition).HasMaxLength(RmaEngineDispositions.MaxLength);
        _ = builder.Property(l => l.Photos);
        _ = builder.Property(l => l.Notes).HasMaxLength(RmaInspectionLog.NotesMaxLength);
        _ = builder.Property(l => l.StockMovementId);
        _ = builder.Property(l => l.SupplierReturnId);
        _ = builder.Property(l => l.OperatorId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RmaAuthorization>().WithMany().HasForeignKey(l => l.RmaId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.RmaId });
    }
}
