// <copyright file="ReturnGradingInspectionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ReturnGradingInspection"/> to the table "returns_grading_inspections".
/// </summary>
public sealed class ReturnGradingInspectionConfiguration : IEntityTypeConfiguration<ReturnGradingInspection>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReturnGradingInspection> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("returns_grading_inspections");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.InspectionNumber).HasMaxLength(ReturnGradingInspection.NumberMaxLength).IsRequired();
        _ = builder.Property(i => i.CustomerReturnId);
        _ = builder.Property(i => i.CustomerReturnLineId);
        _ = builder.Property(i => i.RmaId);
        _ = builder.Property(i => i.RmaLineId);
        _ = builder.Property(i => i.ProductId);
        _ = builder.Property(i => i.SerialNumber).HasMaxLength(ReturnGradingInspection.IdentifierMaxLength);
        _ = builder.Property(i => i.LotNumber).HasMaxLength(ReturnGradingInspection.IdentifierMaxLength);
        _ = builder.Property(i => i.QuantityInspected).HasPrecision(18, 4);
        _ = builder.Property(i => i.Grade).HasMaxLength(30).IsRequired();
        _ = builder.Property(i => i.Disposition).HasMaxLength(40).IsRequired();
        _ = builder.Property(i => i.ChecklistJson);
        _ = builder.Property(i => i.PhotoUrlsJson).IsRequired();
        _ = builder.Property(i => i.OriginalUnitCost).HasPrecision(18, 4);
        _ = builder.Property(i => i.DevaluationPercent).HasPrecision(7, 2);
        _ = builder.Property(i => i.RevaluedUnitCost).HasPrecision(18, 4);
        _ = builder.Property(i => i.TargetWarehouseId);
        _ = builder.Property(i => i.SupplierId);
        _ = builder.Property(i => i.SupplierReturnId);
        _ = builder.Property(i => i.RefurbishedItemId);
        _ = builder.Property(i => i.StockMovementId);
        _ = builder.Property(i => i.InspectorNotes).HasMaxLength(ReturnGradingInspection.NotesMaxLength);
        _ = builder.Property(i => i.InspectedBy);
        _ = builder.Property(i => i.InspectedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => new { i.TenantId, i.InspectionNumber }).IsUnique();
        _ = builder.HasIndex(i => new { i.TenantId, i.Grade });
        _ = builder.HasIndex(i => new { i.TenantId, i.ProductId });
        _ = builder.HasIndex(i => new { i.TenantId, i.CustomerReturnId });
    }
}
