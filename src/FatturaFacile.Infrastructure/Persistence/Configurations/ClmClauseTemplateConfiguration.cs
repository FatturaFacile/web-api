// <copyright file="ClmClauseTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ClmClauseTemplate"/> to the Laravel table "clm_clause_templates": company templates plus the global ones
/// without tenant.
/// </summary>
public sealed class ClmClauseTemplateConfiguration : IEntityTypeConfiguration<ClmClauseTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ClmClauseTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("clm_clause_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.Code).HasMaxLength(ClmClauseTemplate.CodeMaxLength).IsRequired();
        _ = builder.Property(t => t.Category).HasMaxLength(40).IsRequired();
        _ = builder.Property(t => t.Title).HasMaxLength(ClmClauseTemplate.TitleMaxLength).IsRequired();
        _ = builder.Property(t => t.TitleTranslations);
        _ = builder.Property(t => t.Body).IsRequired();
        _ = builder.Property(t => t.BodyTranslations);
        _ = builder.Property(t => t.IsOnerousArt1341);
        _ = builder.Property(t => t.GoverningLaw).HasMaxLength(24).IsRequired();
        _ = builder.Property(t => t.Version);
        _ = builder.Property(t => t.IsActive);
        _ = builder.Property(t => t.SortOrder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => new { t.TenantId, t.Code });
        _ = builder.HasIndex(t => new { t.TenantId, t.Category });
        _ = builder.HasIndex(t => t.IsOnerousArt1341);
    }
}
