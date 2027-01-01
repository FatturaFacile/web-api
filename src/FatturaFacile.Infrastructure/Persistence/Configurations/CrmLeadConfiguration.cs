// <copyright file="CrmLeadConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmLead"/> to "crm_leads".</summary>
public sealed class CrmLeadConfiguration : IEntityTypeConfiguration<CrmLead>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmLead> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_leads");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.FirstName).HasMaxLength(100);
        _ = builder.Property(e => e.LastName).HasMaxLength(100);
        _ = builder.Property(e => e.CompanyName).HasMaxLength(200);
        _ = builder.Property(e => e.Title).HasMaxLength(100);
        _ = builder.Property(e => e.Email).HasMaxLength(150);
        _ = builder.Property(e => e.Phone).HasMaxLength(50);
        _ = builder.Property(e => e.Website).HasMaxLength(255);
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DisqualificationReason).HasMaxLength(255);
        _ = builder.Property(e => e.Rating).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ScoreBreakdown).HasMaxLength(8000);
        _ = builder.Property(e => e.VatNumber).HasMaxLength(30);
        _ = builder.Property(e => e.Industry).HasMaxLength(100);
        _ = builder.Property(e => e.Region).HasMaxLength(100);
        _ = builder.Property(e => e.ProductLine).HasMaxLength(100);
        _ = builder.Property(e => e.Tags).HasMaxLength(4000);
        _ = builder.Property(e => e.PhoneE164).HasMaxLength(20);
        _ = builder.Property(e => e.CompanyNormalized).HasMaxLength(200);
        _ = builder.Property(e => e.ExternalId).HasMaxLength(191);
        _ = builder.Property(e => e.CustomFields).HasMaxLength(8000);
        _ = builder.Property(e => e.ScoreModel).HasMaxLength(20);
        _ = builder.HasIndex(e => new { e.TenantId, e.LeadSourceId, e.ExternalId }).IsUnique().HasFilter("external_id IS NOT NULL AND deleted_at IS NULL");
        _ = builder.Property(e => e.EstimatedRevenue).HasPrecision(18, 2);
        _ = builder.Property(e => e.EstimatedBudget).HasPrecision(18, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.Score });
        _ = builder.HasIndex(e => new { e.TenantId, e.Email });
        _ = builder.HasIndex(e => new { e.TenantId, e.AssignedUserId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmLeadSource>().WithMany().HasForeignKey(e => e.LeadSourceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ConvertedContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<CrmAccount>().WithMany().HasForeignKey(e => e.ConvertedAccountId).OnDelete(DeleteBehavior.SetNull);
    }
}
