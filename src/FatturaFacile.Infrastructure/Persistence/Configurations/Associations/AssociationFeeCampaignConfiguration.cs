// <copyright file="AssociationFeeCampaignConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationFeeCampaign"/>.</summary>
public sealed class AssociationFeeCampaignConfiguration : IEntityTypeConfiguration<AssociationFeeCampaign>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationFeeCampaign> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_fee_campaigns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.CampaignName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.PaymentChannel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.TotalBilledAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.TotalCollectedAmount).HasPrecision(14, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
