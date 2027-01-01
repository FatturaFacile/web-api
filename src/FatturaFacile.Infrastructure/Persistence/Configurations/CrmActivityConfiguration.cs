// <copyright file="CrmActivityConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmActivity"/> to "crm_activities".</summary>
public sealed class CrmActivityConfiguration : IEntityTypeConfiguration<CrmActivity>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmActivity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_activities");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Subject).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Type).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Priority).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RelatedType).HasMaxLength(50);
        _ = builder.Property(e => e.Location).HasMaxLength(255);
        _ = builder.Property(e => e.Outcome).HasMaxLength(100);
        _ = builder.Property(e => e.Notes).HasMaxLength(8000);
        _ = builder.HasIndex(e => new { e.TenantId, e.RelatedType, e.RelatedId });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.DueDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.AssignedUserId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
