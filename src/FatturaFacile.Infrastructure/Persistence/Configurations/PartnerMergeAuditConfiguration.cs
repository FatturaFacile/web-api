// <copyright file="PartnerMergeAuditConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterData;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PartnerMergeAudit"/>.</summary>
public sealed class PartnerMergeAuditConfiguration : IEntityTypeConfiguration<PartnerMergeAudit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PartnerMergeAudit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mdm_merge_audits");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.SurvivorPartnerId);
        _ = builder.Property(e => e.AbsorbedPartnerId);
        _ = builder.Property(e => e.Snapshot).IsRequired();
        _ = builder.Property(e => e.FieldResolutionMap).IsRequired();
        _ = builder.Property(e => e.ReassignedInvoices);
        _ = builder.Property(e => e.ReassignedOrders);
        _ = builder.Property(e => e.ReassignedLedgerEntries);
        _ = builder.Property(e => e.RelationsSummary).IsRequired();
        _ = builder.Property(e => e.ExecutedByUserId);
        _ = builder.HasIndex(e => new { e.TenantId, e.CreatedAt });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
