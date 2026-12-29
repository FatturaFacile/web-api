// <copyright file="ChildcareFeePlanConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Childcare;

/// <summary>Maps <see cref="ChildcareFeePlan"/> to the cc_fee_plans table.</summary>
public sealed class ChildcareFeePlanConfiguration : IEntityTypeConfiguration<ChildcareFeePlan>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChildcareFeePlan> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cc_fee_plans");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Basis).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(12, 2);
        _ = builder.Property(e => e.MealAmount).HasPrecision(12, 2);
        _ = builder.Property(e => e.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Name });
    }
}
