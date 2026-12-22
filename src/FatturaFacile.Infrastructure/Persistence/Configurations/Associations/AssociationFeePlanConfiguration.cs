// <copyright file="AssociationFeePlanConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationFeePlan"/> to the assoc_fee_plans table.
/// </summary>
public sealed class AssociationFeePlanConfiguration : IEntityTypeConfiguration<AssociationFeePlan>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationFeePlan> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_fee_plans");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Code).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Frequency).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(12, 2);
        _ = builder.Property(e => e.TaxRate).HasPrecision(5, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive });
    }
}
