// <copyright file="SurveyResponseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.CustomerSatisfaction;

/// <summary>
/// Maps the survey answers; one invitation holds at most one.
/// </summary>
public sealed class SurveyResponseConfiguration : IEntityTypeConfiguration<SurveyResponse>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SurveyResponse> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("survey_responses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SurveyType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.NormalizedBand).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CommentText).HasMaxLength(SurveyResponse.CommentMaxLength);
        _ = builder.Property(e => e.VoicePath).HasMaxLength(255);
        _ = builder.Property(e => e.VoiceTranscript).HasMaxLength(SurveyResponse.TranscriptMaxLength);
        _ = builder.Property(e => e.SentimentScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.SentimentLabel).HasMaxLength(20);
        _ = builder.Property(e => e.SentimentTopics).HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Property(e => e.DepartmentCode).HasMaxLength(60);
        _ = builder.Property(e => e.ProductLineCode).HasMaxLength(60);
        _ = builder.Property(e => e.BranchCode).HasMaxLength(60);
        _ = builder.Property(e => e.SubmittedVia).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(10);
        _ = builder.Property(e => e.ClientIp).HasMaxLength(45);
        _ = builder.Property(e => e.UserAgent).HasMaxLength(255);
        _ = builder.HasIndex(e => e.SurveyDispatchId).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.InitialClickedAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId });
        _ = builder.HasIndex(e => e.SurveyTemplateId);
        _ = builder.HasOne<SurveyDispatch>().WithMany().HasForeignKey(e => e.SurveyDispatchId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
