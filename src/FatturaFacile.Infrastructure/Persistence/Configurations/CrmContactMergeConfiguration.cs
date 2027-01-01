// <copyright file="CrmContactMergeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmContactMerge"/> to "crm_contact_merges".</summary>
public sealed class CrmContactMergeConfiguration : IEntityTypeConfiguration<CrmContactMerge>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmContactMerge> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_contact_merges");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Repointed);
        _ = builder.Property(e => e.Retained);
        _ = builder.Property(e => e.FilledFields).HasMaxLength(1000);
        _ = builder.Property(e => e.MergedSnapshot);
        _ = builder.HasIndex(e => new { e.TenantId, e.SurvivorContactId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
