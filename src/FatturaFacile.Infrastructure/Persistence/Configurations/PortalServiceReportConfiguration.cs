// <copyright file="PortalServiceReportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Portal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortalServiceReport"/> to "portal_service_reports".
/// </summary>
public sealed class PortalServiceReportConfiguration : IEntityTypeConfiguration<PortalServiceReport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortalServiceReport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("portal_service_reports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactId).IsRequired();
        _ = builder.Property(e => e.ReportNumber).HasMaxLength(PortalServiceReport.TextMaxLength).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(PortalServiceReport.TextMaxLength).IsRequired();
        _ = builder.Property(e => e.ReportDate);
        _ = builder.Property(e => e.SiteAddress).HasMaxLength(PortalServiceReport.TextMaxLength);
        _ = builder.Property(e => e.CustomerNotes);
        _ = builder.Property(e => e.TotalHours).HasPrecision(18, 2);
        _ = builder.Property(e => e.SignedAt);
        _ = builder.Property(e => e.IsPortalVisible).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId });
    }
}
