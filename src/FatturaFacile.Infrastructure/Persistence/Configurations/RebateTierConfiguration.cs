// <copyright file="RebateTierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Rebates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RebateTier"/> to the Laravel table "rebate_tiers".
/// </summary>
public sealed class RebateTierConfiguration : IEntityTypeConfiguration<RebateTier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RebateTier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rebate_tiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.AgreementId).IsRequired();
        _ = builder.Property(e => e.ThresholdAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.RatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.FlatAmount).HasPrecision(15, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RebateAgreement>().WithMany().HasForeignKey(e => e.AgreementId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.AgreementId, e.ThresholdAmount });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
