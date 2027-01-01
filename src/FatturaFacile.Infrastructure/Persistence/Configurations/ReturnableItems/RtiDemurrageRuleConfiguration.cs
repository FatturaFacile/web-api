// <copyright file="RtiDemurrageRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ReturnableItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ReturnableItems;

/// <summary>
/// Mapping of <see cref="RtiDemurrageRule"/>.
/// </summary>
public sealed class RtiDemurrageRuleConfiguration : IEntityTypeConfiguration<RtiDemurrageRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RtiDemurrageRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rti_demurrage_free_days_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CounterpartyType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.DailyDemurrageRate).HasPrecision(12, 4);
        _ = builder.Property(e => e.ReplacementUnitPrice).HasPrecision(14, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.CounterpartyType });
        _ = builder.HasIndex(e => new { e.TenantId, e.ContainerTypeId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
