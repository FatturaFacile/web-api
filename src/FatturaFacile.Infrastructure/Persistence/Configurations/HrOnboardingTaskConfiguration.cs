// <copyright file="HrOnboardingTaskConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OnboardingTask"/> to the hr_onboarding_tasks table.</summary>
public sealed class HrOnboardingTaskConfiguration : IEntityTypeConfiguration<OnboardingTask>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OnboardingTask> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_onboarding_tasks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.OnboardingChecklistId);
        _ = builder.Property(e => e.Title).HasMaxLength(180).IsRequired();
        _ = builder.Property(e => e.Code).HasMaxLength(40);
        _ = builder.Property(e => e.DueOn);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.CompletedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.OnboardingChecklistId });
    }
}
