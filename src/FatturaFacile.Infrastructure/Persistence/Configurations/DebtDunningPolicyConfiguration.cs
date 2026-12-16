// <copyright file="DebtDunningPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the dunning policy of the debt collection (<see cref="DunningPolicy"/>) to the Laravel table "dc_policies".</summary>
public sealed class DebtDunningPolicyConfiguration : IEntityTypeConfiguration<DunningPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dc_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.IsDefault);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.MinOverdueAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.InterestBasis).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ContractualRatePercent).HasPrecision(7, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.Jurisdiction, e.IsActive });
    }
}
