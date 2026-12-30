// <copyright file="BiDashboardConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BiDashboard"/>.</summary>
public sealed class BiDashboardConfiguration : IEntityTypeConfiguration<BiDashboard>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BiDashboard> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("bi_dashboards");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.OwnerId);
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(2000);
        _ = builder.Property(e => e.Visibility).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.FiltersJson);
        _ = builder.HasIndex(e => new { e.TenantId, e.OwnerId });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
