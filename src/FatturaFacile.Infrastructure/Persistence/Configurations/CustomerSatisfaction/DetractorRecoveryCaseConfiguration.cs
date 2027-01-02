// <copyright file="DetractorRecoveryCaseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.CustomerSatisfaction;

/// <summary>
/// Maps the recovery cases; one answer opens at most one.
/// </summary>
public sealed class DetractorRecoveryCaseConfiguration : IEntityTypeConfiguration<DetractorRecoveryCase>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DetractorRecoveryCase> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("detractor_recovery_cases");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Priority).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PreviousChurnRisk).HasMaxLength(20);
        _ = builder.Property(e => e.NewChurnRisk).HasMaxLength(20);
        _ = builder.Property(e => e.ResolutionSummary).HasMaxLength(DetractorRecoveryCase.SummaryMaxLength);
        _ = builder.Property(e => e.RootCauseCode).HasMaxLength(DetractorRecoveryCase.RootCauseMaxLength);
        _ = builder.HasIndex(e => e.SurveyResponseId).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.SlaDueAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId });
        _ = builder.HasOne<SurveyResponse>().WithMany().HasForeignKey(e => e.SurveyResponseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
