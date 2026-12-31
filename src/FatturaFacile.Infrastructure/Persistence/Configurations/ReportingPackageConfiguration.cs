// <copyright file="ReportingPackageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ReportingPackage"/> to "cons_reporting_packages".</summary>
public sealed class ReportingPackageConfiguration : IEntityTypeConfiguration<ReportingPackage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReportingPackage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cons_reporting_packages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PerimeterId);
        _ = builder.Property(e => e.NodeId);
        _ = builder.Property(e => e.LinesCount);
        _ = builder.Property(e => e.IsBalanced);
        _ = builder.Property(e => e.ImportedAt);
        _ = builder.Property(e => e.Source).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.FileName).HasMaxLength(200);
        _ = builder.Property(e => e.TotalDebit).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalCredit).HasPrecision(18, 4);
        _ = builder.HasOne<GroupPerimeter>().WithMany().HasForeignKey(e => e.PerimeterId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PerimeterId, e.NodeId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
