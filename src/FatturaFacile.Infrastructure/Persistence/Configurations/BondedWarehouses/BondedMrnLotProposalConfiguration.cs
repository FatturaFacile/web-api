// <copyright file="BondedMrnLotProposalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.BondedWarehouses;

/// <summary>
/// Mapping of <see cref="BondedMrnLotProposal"/>. No foreign key to the customs tables: the modules are linked by a notification.
/// </summary>
public sealed class BondedMrnLotProposalConfiguration : IEntityTypeConfiguration<BondedMrnLotProposal>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BondedMrnLotProposal> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_bonded_mrn_lot_proposals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Trigger).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Mrn).HasMaxLength(21).IsRequired();
        _ = builder.Property(e => e.TaricHsCode).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.CountryOfOrigin).HasMaxLength(2);
        _ = builder.Property(e => e.SuggestedQuantity).HasPrecision(15, 4);
        _ = builder.Property(e => e.NetWeightKg).HasPrecision(15, 3);
        _ = builder.Property(e => e.GrossWeightKg).HasPrecision(15, 3);
        _ = builder.Property(e => e.CustomsStatisticalValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.DutyRatePercent).HasPrecision(9, 4);
        _ = builder.Property(e => e.Status).HasMaxLength(15).IsRequired();
        _ = builder.Property(e => e.FailureReason).HasMaxLength(500);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.CustomsDeclarationItemId).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.Mrn });
    }
}
