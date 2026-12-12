// <copyright file="WmsOperatorClaimConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WmsOperatorClaim"/> to "wms_operator_claims".
/// </summary>
public sealed class WmsOperatorClaimConfiguration : IEntityTypeConfiguration<WmsOperatorClaim>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WmsOperatorClaim> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_operator_claims");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.UserId).IsRequired();
        _ = builder.Property(e => e.ClaimedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId });
    }
}
