// <copyright file="WaiverTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WaiverTemplate"/> to the Laravel table "adv_waiver_templates".
/// </summary>
public sealed class WaiverTemplateConfiguration : IEntityTypeConfiguration<WaiverTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WaiverTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_waiver_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.VersionId).HasMaxLength(SafetyWaiver.VersionMaxLength).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(WaiverTemplate.LocaleMaxLength).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(WaiverTemplate.TitleMaxLength).IsRequired();
        _ = builder.Property(e => e.Paragraphs).HasSnakeCaseJsonConversion().IsRequired();
        _ = builder.Property(e => e.Rules).HasSnakeCaseJsonConversion().IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.VersionId, e.Locale });
    }
}
