// <copyright file="SupplierOnboardingAnswerConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierMaster;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SupplierOnboardingAnswer"/> to "supplier_onboarding_answers".</summary>
public sealed class SupplierOnboardingAnswerConfiguration : IEntityTypeConfiguration<SupplierOnboardingAnswer>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierOnboardingAnswer> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_onboarding_answers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Score).HasPrecision(5, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SupplierOnboarding>().WithMany().HasForeignKey(e => e.OnboardingId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.OnboardingId, e.QuestionId });
    }
}
