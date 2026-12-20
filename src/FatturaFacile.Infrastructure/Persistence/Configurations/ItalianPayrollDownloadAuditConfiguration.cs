// <copyright file="ItalianPayrollDownloadAuditConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianPayroll;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ItalianPayrollDownloadAudit"/> to the ipp_download_audits table.</summary>
public sealed class ItalianPayrollDownloadAuditConfiguration : IEntityTypeConfiguration<ItalianPayrollDownloadAudit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianPayrollDownloadAudit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ipp_download_audits");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DistributionId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.DocumentKind).HasMaxLength(30);
        _ = builder.Property(e => e.IpAddress).HasMaxLength(64);
        _ = builder.Property(e => e.UserAgent).HasMaxLength(500);
        _ = builder.Property(e => e.BiometricConfirmed);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.DistributionId });
    }
}
