// <copyright file="MrpActionProposalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MrpActionProposal"/>.</summary>
public sealed class MrpActionProposalConfiguration : IEntityTypeConfiguration<MrpActionProposal>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MrpActionProposal> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mrp_action_proposals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.RunId);
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.BomId);
        _ = builder.Property(e => e.WorkCenterId);
        _ = builder.Property(e => e.LowLevelCode);
        _ = builder.Property(e => e.ProposalType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.GrossRequirementQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.ProjectedOnHandQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.NetRequirementQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.RequiredQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.SuggestedOrderQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.NeedByDate);
        _ = builder.Property(e => e.ReleaseOrderByDate);
        _ = builder.Property(e => e.PlannedStartAt);
        _ = builder.Property(e => e.PlannedEndAt);
        _ = builder.Property(e => e.Pegging).HasSnakeCaseJsonConversion().IsRequired();
        _ = builder.Property(e => e.ExceptionFlags).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.SupplyReference).HasMaxLength(100);
        _ = builder.Property(e => e.FirmReferenceType).HasMaxLength(40);
        _ = builder.Property(e => e.FirmReferenceId);
        _ = builder.Property(e => e.FirmedAt);
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.RunId, e.NeedByDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
