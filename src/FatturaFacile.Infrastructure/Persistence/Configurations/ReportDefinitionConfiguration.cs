// <copyright file="ReportDefinitionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ReportDefinition"/>.</summary>
public sealed class ReportDefinitionConfiguration : IEntityTypeConfiguration<ReportDefinition>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReportDefinition> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("analytics_report_definitions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.UserId);
        _ = builder.Property(d => d.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(d => d.Description).HasMaxLength(2000);
        _ = builder.Property(d => d.KpisJson).IsRequired();
        _ = builder.Property(d => d.PeriodPreset).HasMaxLength(20).IsRequired();
        _ = builder.Property(d => d.FromDate);
        _ = builder.Property(d => d.ToDate);
        _ = builder.Property(d => d.Compare).HasMaxLength(20).IsRequired();
        _ = builder.Property(d => d.IsShared);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(d => new { d.TenantId, d.UserId, d.Name });
    }
}
