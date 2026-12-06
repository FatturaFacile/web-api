// <copyright file="SalesTargetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SalesTarget"/> to "sales_targets". The tenant, the representative and the team cascade on delete.
/// </summary>
public sealed class SalesTargetConfiguration : IEntityTypeConfiguration<SalesTarget>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SalesTarget> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sales_targets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.SalesRepresentativeId);
        _ = builder.Property(t => t.SalesTeamId);
        _ = builder.Property(t => t.PeriodStart);
        _ = builder.Property(t => t.PeriodEnd);
        _ = builder.Property(t => t.TargetAmount).HasPrecision(18, 2);
        _ = builder.Property(t => t.Currency).HasMaxLength(3).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesRepresentative>().WithMany().HasForeignKey(t => t.SalesRepresentativeId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesTeam>().WithMany().HasForeignKey(t => t.SalesTeamId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => new { t.TenantId, t.PeriodStart });
    }
}
