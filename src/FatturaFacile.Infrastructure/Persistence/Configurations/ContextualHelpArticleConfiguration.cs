// <copyright file="ContextualHelpArticleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContextualHelpArticle"/> to the Laravel table "academy_contextual_help_articles".
/// </summary>
public sealed class ContextualHelpArticleConfiguration : IEntityTypeConfiguration<ContextualHelpArticle>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContextualHelpArticle> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("academy_contextual_help_articles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RoutePattern).HasMaxLength(ContextualHelpArticle.RoutePatternMaxLength).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(ContextualHelpArticle.LocaleMaxLength).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(ContextualHelpArticle.TitleMaxLength).IsRequired();
        _ = builder.Property(e => e.BodyMarkdown).IsRequired();
        _ = builder.Property(e => e.FieldTooltipsJson).HasAcademyJsonConversion();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.RoutePattern, e.Locale }, "academy_help_route_locale_unique").IsUnique();
    }
}
