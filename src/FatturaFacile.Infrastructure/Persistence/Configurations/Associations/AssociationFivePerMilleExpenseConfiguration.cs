// <copyright file="AssociationFivePerMilleExpenseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationFivePerMilleExpense"/> to the assoc_five_per_mille_expenses table.</summary>
public sealed class AssociationFivePerMilleExpenseConfiguration : IEntityTypeConfiguration<AssociationFivePerMilleExpense>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationFivePerMilleExpense> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_five_per_mille_expenses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Description).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(14, 2);
        _ = builder.HasOne<AssociationFivePerMilleAllocation>().WithMany().HasForeignKey(e => e.AllocationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationExpenseCategory>().WithMany().HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.AllocationId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
