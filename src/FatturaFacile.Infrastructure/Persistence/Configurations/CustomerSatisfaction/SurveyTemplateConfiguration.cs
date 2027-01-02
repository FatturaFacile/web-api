// <copyright file="SurveyTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.CustomerSatisfaction;

/// <summary>
/// Mapping of <see cref="SurveyTemplate"/>. The code index is not unique: a deleted rule frees its code.
/// </summary>
public sealed class SurveyTemplateConfiguration : IEntityTypeConfiguration<SurveyTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SurveyTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("survey_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(SurveyTemplate.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(SurveyTemplate.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(SurveyTemplate.DescriptionMaxLength);
        _ = builder.Property(e => e.SurveyType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.TriggerEvent).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.TriggerFilters).HasSnakeCaseJsonConversion();
        _ = builder.Property(e => e.Channels).HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Property(e => e.Messages).HasSnakeCaseJsonConversion();
        _ = builder.Property(e => e.FollowUpConfig).HasSnakeCaseJsonConversion();
        _ = builder.Property(e => e.Dimensions).HasSnakeCaseJsonConversion();
        _ = builder.Ignore(e => e.EffectiveDetractorThreshold);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => new { e.TenantId, e.TriggerEvent, e.IsActive });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
