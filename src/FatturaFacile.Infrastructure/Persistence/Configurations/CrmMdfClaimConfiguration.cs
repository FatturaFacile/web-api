// <copyright file="CrmMdfClaimConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmMdfClaim"/> to "crm_mdf_claims".</summary>
public sealed class CrmMdfClaimConfiguration : IEntityTypeConfiguration<CrmMdfClaim>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmMdfClaim> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_mdf_claims");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Activity).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DecisionReason).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.FundId });
        _ = builder.HasOne<CrmMdfFund>().WithMany().HasForeignKey(e => e.FundId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
