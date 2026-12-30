// <copyright file="ReportingPackageLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ReportingPackageLine"/> to "cons_reporting_package_lines".</summary>
public sealed class ReportingPackageLineConfiguration : IEntityTypeConfiguration<ReportingPackageLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReportingPackageLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cons_reporting_package_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PerimeterId);
        _ = builder.Property(e => e.PackageId);
        _ = builder.Property(e => e.LineNo);
        _ = builder.Property(e => e.CounterpartyNodeId);
        _ = builder.Property(e => e.AccountCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.AccountName).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.GroupAccountCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Nature).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.IcTag).HasMaxLength(30);
        _ = builder.Property(e => e.Debit).HasPrecision(18, 4);
        _ = builder.Property(e => e.Credit).HasPrecision(18, 4);
        _ = builder.Property(e => e.Balance).HasPrecision(18, 4);
        _ = builder.Property(e => e.OpeningBalance).HasPrecision(18, 4);
        _ = builder.HasOne<GroupPerimeter>().WithMany().HasForeignKey(e => e.PerimeterId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PackageId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
