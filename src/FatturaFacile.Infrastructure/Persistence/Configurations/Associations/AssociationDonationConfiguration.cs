// <copyright file="AssociationDonationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationDonation"/> to the assoc_donations table.
/// </summary>
public sealed class AssociationDonationConfiguration : IEntityTypeConfiguration<AssociationDonation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationDonation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_donations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(14, 2);
        _ = builder.Property(e => e.PaymentMethod).HasMaxLength(20);
        _ = builder.Property(e => e.PaymentChannel).HasMaxLength(20);
        _ = builder.Property(e => e.NonDeductibleReason).HasMaxLength(60);
        _ = builder.Property(e => e.Purpose).HasMaxLength(500);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CertificateId).IsConcurrencyToken();
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasIndex(e => e.CertificateId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
