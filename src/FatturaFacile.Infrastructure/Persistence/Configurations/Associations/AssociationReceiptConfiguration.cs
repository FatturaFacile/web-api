// <copyright file="AssociationReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationReceipt"/> to the assoc_receipts table.
/// </summary>
public sealed class AssociationReceiptConfiguration : IEntityTypeConfiguration<AssociationReceipt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Number).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(12, 2);
        _ = builder.Property(e => e.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.HolderProtected).IsRequired();
        _ = builder.Property(e => e.CancellationReason).HasMaxLength(500);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.SequentialNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.MemberId });
    }
}
