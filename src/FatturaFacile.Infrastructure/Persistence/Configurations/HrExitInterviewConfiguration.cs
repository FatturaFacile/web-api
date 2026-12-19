// <copyright file="HrExitInterviewConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExitInterview"/> to the hr_exit_interviews table.</summary>
public sealed class HrExitInterviewConfiguration : IEntityTypeConfiguration<ExitInterview>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExitInterview> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_exit_interviews");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.OnboardingChecklistId);
        _ = builder.Property(e => e.InterviewerEmployeeId);
        _ = builder.Property(e => e.ConductedOn);
        _ = builder.Property(e => e.ReasonCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.WouldRecommend);
        _ = builder.Property(e => e.EligibleForRehire);
        _ = builder.Property(e => e.SatisfactionRating);
        _ = builder.Property(e => e.Feedback);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ReasonCode });
    }
}
