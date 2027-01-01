// <copyright file="CrmLeadDuplicateCandidateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmLeadDuplicateCandidate"/> to "crm_lead_duplicate_candidates".</summary>
public sealed class CrmLeadDuplicateCandidateConfiguration : IEntityTypeConfiguration<CrmLeadDuplicateCandidate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmLeadDuplicateCandidate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_lead_duplicate_candidates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MatchType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Confidence).HasPrecision(5, 4);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.LeadId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmLead>().WithMany().HasForeignKey(e => e.LeadId).OnDelete(DeleteBehavior.Cascade);
    }
}
