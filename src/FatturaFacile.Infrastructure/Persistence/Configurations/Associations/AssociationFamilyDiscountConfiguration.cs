// <copyright file="AssociationFamilyDiscountConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationFamilyDiscount"/> to the assoc_family_discounts table.
/// </summary>
public sealed class AssociationFamilyDiscountConfiguration : IEntityTypeConfiguration<AssociationFamilyDiscount>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationFamilyDiscount> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_family_discounts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Percentage).HasPrecision(5, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive });
    }
}
