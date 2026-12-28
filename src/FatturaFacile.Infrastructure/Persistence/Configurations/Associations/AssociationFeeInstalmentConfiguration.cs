// <copyright file="AssociationFeeInstalmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationFeeInstalment"/> to the assoc_fee_instalments table.
/// </summary>
public sealed class AssociationFeeInstalmentConfiguration : IEntityTypeConfiguration<AssociationFeeInstalment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationFeeInstalment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_fee_instalments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Amount).HasPrecision(12, 2);
        _ = builder.Property(e => e.PaidAmount).HasPrecision(12, 2).IsConcurrencyToken();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Ignore(e => e.Outstanding);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationFeeAssignment>().WithMany().HasForeignKey(e => e.FeeAssignmentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.DueOn });
        _ = builder.HasIndex(e => e.FeeAssignmentId);
    }
}
