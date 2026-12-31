// <copyright file="AssociationDonationReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationDonationReceipt"/> to the assoc_donation_receipts table.
/// </summary>
public sealed class AssociationDonationReceiptConfiguration : IEntityTypeConfiguration<AssociationDonationReceipt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationDonationReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_donation_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Number).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(14, 2);
        _ = builder.Property(e => e.HolderProtected).IsRequired();
        _ = builder.Property(e => e.CancellationReason).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique();
        _ = builder.HasIndex(e => e.DonationId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationDonation>().WithMany().HasForeignKey(e => e.DonationId).OnDelete(DeleteBehavior.Restrict);
    }
}
