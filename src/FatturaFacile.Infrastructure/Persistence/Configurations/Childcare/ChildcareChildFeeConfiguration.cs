// <copyright file="ChildcareChildFeeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Childcare;

/// <summary>Maps <see cref="ChildcareChildFee"/> to the cc_child_fees table.</summary>
public sealed class ChildcareChildFeeConfiguration : IEntityTypeConfiguration<ChildcareChildFee>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChildcareChildFee> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cc_child_fees");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ChildcareChild>().WithMany().HasForeignKey(e => e.ChildId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ChildcareFeePlan>().WithMany().HasForeignKey(e => e.FeePlanId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.ChildId });
    }
}
