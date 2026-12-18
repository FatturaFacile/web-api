// <copyright file="HrOnboardingChecklistConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OnboardingChecklist"/> to the hr_onboarding_checklists table.</summary>
public sealed class HrOnboardingChecklistConfiguration : IEntityTypeConfiguration<OnboardingChecklist>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OnboardingChecklist> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_onboarding_checklists");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.OnboardingTemplateId);
        _ = builder.Property(e => e.ReferenceDate);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
    }
}
