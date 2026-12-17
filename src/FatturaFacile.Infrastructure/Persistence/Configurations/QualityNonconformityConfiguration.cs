// <copyright file="QualityNonconformityConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityNonconformity"/>.</summary>
public sealed class QualityNonconformityConfiguration : IEntityTypeConfiguration<QualityNonconformity>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualityNonconformity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_nonconformities");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Number).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(4000);
        _ = builder.Property(e => e.Source).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Severity).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Priority).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Department).HasMaxLength(120);
        _ = builder.Property(e => e.DetectedAt);
        _ = builder.Property(e => e.DetectedBy);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.OwnerId);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.MfgNonConformanceId);
        _ = builder.Property(e => e.AuditFindingId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.StockLotId);
        _ = builder.Property(e => e.LotNumber).HasMaxLength(80);
        _ = builder.Property(e => e.PurchaseOrderId);
        _ = builder.Property(e => e.SalesOrderId);
        _ = builder.Property(e => e.ProductionOrderId);
        _ = builder.Property(e => e.InspectionPlanId);
        _ = builder.Property(e => e.AffectedQuantity).HasPrecision(18, 3);
        _ = builder.Property(e => e.BlockedQuantity).HasPrecision(18, 3);
        _ = builder.Property(e => e.ContainmentType).HasMaxLength(30);
        _ = builder.Property(e => e.ContainmentAction).HasMaxLength(4000);
        _ = builder.Property(e => e.ContainmentCompletedAt);
        _ = builder.Property(e => e.RootCause).HasMaxLength(4000);
        _ = builder.Property(e => e.NonQualityCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.CostCurrency).HasMaxLength(3);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.ClosedBy);
        _ = builder.Property(e => e.ClosureNotes).HasMaxLength(4000);
        _ = builder.Property(e => e.Disposition).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DispositionNotes).HasMaxLength(2000);
        _ = builder.Property(e => e.SerialNumber).HasMaxLength(80);
        _ = builder.Property(e => e.Unit).HasMaxLength(20);
        _ = builder.Property(e => e.DispositionedAt);
        _ = builder.Property(e => e.DispositionedBy);
        _ = builder.Property(e => e.InspectionId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.OriginLocationId);
        _ = builder.Property(e => e.QuarantineLocationId);
        _ = builder.Property(e => e.IsQuarantined);
        _ = builder.Property(e => e.ConcessionGranted);
        _ = builder.Property(e => e.ReworkOrderId);
        _ = builder.Property(e => e.ScrapWriteoffId);
        _ = builder.Property(e => e.SupplierReturnId);
        _ = builder.Property(e => e.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.ScrapCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.ReworkLaborCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.ReworkMaterialCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.AdminCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.ReturnCost).HasPrecision(18, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.DetectedAt });
    }
}
