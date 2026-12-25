// <copyright file="PerimeterAuditEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PerimeterAuditEvent"/> to "cons_audit_events".</summary>
public sealed class PerimeterAuditEventConfiguration : IEntityTypeConfiguration<PerimeterAuditEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PerimeterAuditEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cons_audit_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PerimeterId);
        _ = builder.Property(e => e.Action).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.PayloadJson);
        _ = builder.HasIndex(e => new { e.TenantId, e.PerimeterId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
