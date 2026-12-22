// <copyright file="AssistantQuestionLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Assistant;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AssistantQuestionLog"/> to the assistant_question_logs table.
/// </summary>
public sealed class AssistantQuestionLogConfiguration : IEntityTypeConfiguration<AssistantQuestionLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssistantQuestionLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assistant_question_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ThreadId);
        _ = builder.Property(e => e.UserId).IsRequired();
        _ = builder.Property(e => e.Role).HasMaxLength(AssistantQuestionLog.RoleMaxLength);
        _ = builder.Property(e => e.Question).IsRequired();
        _ = builder.Property(e => e.Resolver).HasMaxLength(AssistantQuestionLog.ResolverMaxLength).IsRequired();
        _ = builder.Property(e => e.QueryKey).HasMaxLength(AssistantQuestionLog.QueryKeyMaxLength);
        _ = builder.Property(e => e.ParametersJson).IsRequired();
        _ = builder.Property(e => e.Outcome).HasMaxLength(AssistantQuestionLog.OutcomeMaxLength).IsRequired();
        _ = builder.Property(e => e.RowCount);
        _ = builder.Property(e => e.Feedback).HasMaxLength(AssistantQuestionLog.FeedbackMaxLength);
        _ = builder.Property(e => e.FeedbackComment).HasMaxLength(AssistantQuestionLog.FeedbackCommentMaxLength);
        _ = builder.Property(e => e.FeedbackAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasIndex(e => e.UserId);
        _ = builder.HasIndex(e => e.ThreadId);
        _ = builder.HasIndex(e => e.QueryKey);
        _ = builder.HasIndex(e => e.Outcome);
    }
}
