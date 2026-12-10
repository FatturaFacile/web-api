// <copyright file="AiOptOutConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the objections to the AI processing (table "ai_opt_outs").
/// </summary>
public sealed class AiOptOutConfiguration : IEntityTypeConfiguration<AiOptOut>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AiOptOut> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ai_opt_outs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SubjectType).HasMaxLength(OptOutSubjectTypes.MaxLength).IsRequired();
        _ = builder.Property(e => e.SubjectId);
        _ = builder.Property(e => e.Reason).HasMaxLength(AiOptOut.ReasonMaxLength);
        _ = builder.Property(e => e.OptedOutBy);
        _ = builder.Property(e => e.OptedOutAt);
        _ = builder.Property(e => e.RevokedAt);
        _ = builder.Property(e => e.RevokedBy);
        _ = builder.Ignore(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SubjectType, e.SubjectId }).HasDatabaseName("aioo_subject_idx");
    }
}
