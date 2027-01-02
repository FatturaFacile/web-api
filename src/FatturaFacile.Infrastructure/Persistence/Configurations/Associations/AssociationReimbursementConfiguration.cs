// <copyright file="AssociationReimbursementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>EF Core mapping of <see cref="AssociationReimbursement"/>.</summary>
public sealed class AssociationReimbursementConfiguration : IEntityTypeConfiguration<AssociationReimbursement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationReimbursement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_reimbursements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.Vehicle).HasMaxLength(100);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(500);
        _ = builder.Property(e => e.PaymentMethod).HasMaxLength(20);
        _ = builder.Property(e => e.DistanceKm).HasPrecision(10, 2);
        _ = builder.Property(e => e.UnitPrice).HasPrecision(10, 4);
        _ = builder.Property(e => e.Amount).HasPrecision(12, 2);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.IncurredOn });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
