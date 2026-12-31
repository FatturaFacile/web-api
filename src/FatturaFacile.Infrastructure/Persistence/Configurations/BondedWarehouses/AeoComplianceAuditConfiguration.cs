// <copyright file="AeoComplianceAuditConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.BondedWarehouses;

/// <summary>
/// Mapping of <see cref="AeoComplianceAudit"/>.
/// </summary>
public sealed class AeoComplianceAuditConfiguration : IEntityTypeConfiguration<AeoComplianceAudit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AeoComplianceAudit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("aeo_compliance_audits");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AuditType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.WmsPhysicalQuantity).HasPrecision(16, 4);
        _ = builder.Property(e => e.CustomsLedgerQuantity).HasPrecision(16, 4);
        _ = builder.Property(e => e.DiscrepancyQuantity).HasPrecision(16, 4);
        _ = builder.Property(e => e.DiscrepancyStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PartnerOrCarrierName).HasMaxLength(190);
        _ = builder.Property(e => e.PartnerAeoStatus).HasMaxLength(10);
        _ = builder.Property(e => e.Findings).HasMaxLength(2000);
        _ = builder.Property(e => e.CorrectiveAction).HasMaxLength(2000);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CustomsWarehouseAuthorization>().WithMany().HasForeignKey(e => e.AuthorizationId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<BondedMrnLot>().WithMany().HasForeignKey(e => e.MrnLotId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.AuthorizationId, e.AuditDate });
    }
}
