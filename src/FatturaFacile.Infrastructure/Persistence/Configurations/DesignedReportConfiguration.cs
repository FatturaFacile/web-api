// <copyright file="DesignedReportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the designed analytics reports.</summary>
public sealed class DesignedReportConfiguration : IEntityTypeConfiguration<DesignedReport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DesignedReport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("analytics_designed_reports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.UserId);
        _ = builder.Property(d => d.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(d => d.Description).HasMaxLength(2000);
        _ = builder.Property(d => d.Dataset).HasMaxLength(40).IsRequired();
        _ = builder.Property(d => d.SpecJson).IsRequired();
        _ = builder.Property(d => d.PivotJson);
        _ = builder.Property(d => d.CalculatedFieldsJson).IsRequired();
        _ = builder.Property(d => d.FormattingJson).IsRequired();
        _ = builder.Property(d => d.ChartJson);
        _ = builder.Property(d => d.Visibility).HasMaxLength(20).IsRequired();
        _ = builder.Property(d => d.SharedRoleIdsJson).IsRequired();
        _ = builder.Property(d => d.SharedWithJson).IsRequired();
        _ = builder.Property(d => d.IsShared);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(d => new { d.TenantId, d.UserId, d.Name });
    }
}
