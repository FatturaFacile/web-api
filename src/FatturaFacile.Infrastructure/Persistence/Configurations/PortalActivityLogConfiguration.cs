// <copyright file="PortalActivityLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Portal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortalActivityLog"/> to "portal_activity_logs".
/// </summary>
public sealed class PortalActivityLogConfiguration : IEntityTypeConfiguration<PortalActivityLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortalActivityLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("portal_activity_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactId).IsRequired();
        _ = builder.Property(e => e.PortalAccessTokenId).IsRequired();
        _ = builder.Property(e => e.Action).HasMaxLength(PortalActivityLog.ActionMaxLength).IsRequired();
        _ = builder.Property(e => e.SubjectType).HasMaxLength(PortalActivityLog.SubjectTypeMaxLength);
        _ = builder.Property(e => e.SubjectId);
        _ = builder.Property(e => e.IpAddress).HasMaxLength(PortalActivityLog.IpAddressMaxLength).IsRequired();
        _ = builder.Property(e => e.UserAgent).HasMaxLength(PortalActivityLog.UserAgentMaxLength);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId });
        _ = builder.HasIndex(e => e.PortalAccessTokenId);
    }
}
