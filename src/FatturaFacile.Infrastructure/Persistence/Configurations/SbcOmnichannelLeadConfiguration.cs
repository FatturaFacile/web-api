// <copyright file="SbcOmnichannelLeadConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcOmnichannelLead"/> to "sbc_omnichannel_leads". The tenant cascades on delete.
/// </summary>
public sealed class SbcOmnichannelLeadConfiguration : IEntityTypeConfiguration<SbcOmnichannelLead>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcOmnichannelLead> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_omnichannel_leads");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.DuplicateOfId).HasColumnName("duplicate_of_id");
        _ = builder.Property(e => e.ConvertedDossierId).HasColumnName("converted_dossier_id");
        _ = builder.Property(e => e.LeadCode).HasColumnName("lead_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.SourceChannel).HasColumnName("source_channel").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.CompanyName).HasColumnName("company_name").HasMaxLength(255);
        _ = builder.Property(e => e.Email).HasColumnName("email").HasMaxLength(255);
        _ = builder.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(255);
        _ = builder.Property(e => e.Country).HasColumnName("country").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.FiscalIdentifier).HasColumnName("fiscal_identifier").HasMaxLength(255);
        _ = builder.Property(e => e.DedupHash).HasColumnName("dedup_hash").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.IsDuplicate).HasColumnName("is_duplicate");
        _ = builder.Property(e => e.DemographicScore).HasColumnName("demographic_score");
        _ = builder.Property(e => e.BehavioralScore).HasColumnName("behavioral_score");
        _ = builder.Property(e => e.FirmographicScore).HasColumnName("firmographic_score");
        _ = builder.Property(e => e.TotalScore).HasColumnName("total_score");
        _ = builder.Property(e => e.LifecycleStage).HasColumnName("lifecycle_stage").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.AssignedRepName).HasColumnName("assigned_rep_name").HasMaxLength(255);
        _ = builder.Property(e => e.AssignedTerritory).HasColumnName("assigned_territory").HasMaxLength(255);
        _ = builder.Property(e => e.RoutingRuleApplied).HasColumnName("routing_rule_applied").HasMaxLength(255);
        _ = builder.Property(e => e.UtmMetadata).HasColumnName("utm_metadata");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
