// <copyright file="CreditInsurancePolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CreditInsurancePolicy"/> to the Laravel table "credit_insurance_policies".</summary>
public sealed class CreditInsurancePolicyConfiguration : IEntityTypeConfiguration<CreditInsurancePolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditInsurancePolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("credit_insurance_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Insurer).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.PolicyNumber).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.StartsOn);
        _ = builder.Property(e => e.EndsOn);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.CoveragePercentage).HasPrecision(5, 2);
        _ = builder.Property(e => e.MaxTotalCover).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.StartsOn });
    }
}
