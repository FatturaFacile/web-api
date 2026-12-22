// <copyright file="PortalServiceReportLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Portal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortalServiceReportLine"/> to "portal_service_report_lines".
/// </summary>
public sealed class PortalServiceReportLineConfiguration : IEntityTypeConfiguration<PortalServiceReportLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortalServiceReportLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("portal_service_report_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ServiceReportId).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(PortalServiceReportLine.TextMaxLength).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitOfMeasure).HasMaxLength(PortalServiceReportLine.UnitMaxLength);
        _ = builder.Property(e => e.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.LineTotal).HasPrecision(18, 2);
        _ = builder.Property(e => e.Position);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PortalServiceReport>().WithMany().HasForeignKey(e => e.ServiceReportId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ServiceReportId });
    }
}
