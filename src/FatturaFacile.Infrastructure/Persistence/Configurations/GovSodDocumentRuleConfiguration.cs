// <copyright file="GovSodDocumentRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GovSodDocumentRule"/> to "gov_sod_document_rules".</summary>
public sealed class GovSodDocumentRuleConfiguration : IEntityTypeConfiguration<GovSodDocumentRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GovSodDocumentRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gov_sod_document_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.DocumentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Severity).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.DocumentType }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
