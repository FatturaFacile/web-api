// <copyright file="GoodsReceivingQcRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="GoodsReceivingQcRule"/> to "goods_receiving_qc_rules". The scope is not a unique index: a removed rule is
/// soft-deleted and the scope can be saved again.
/// </summary>
public sealed class GoodsReceivingQcRuleConfiguration : IEntityTypeConfiguration<GoodsReceivingQcRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GoodsReceivingQcRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("goods_receiving_qc_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.ScopeType).HasMaxLength(24).IsRequired();
        _ = builder.Property(r => r.ScopeId);
        _ = builder.Property(r => r.IsRequired);
        _ = builder.Property(r => r.Notes);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.ScopeType, r.ScopeId });
    }
}
