// <copyright file="AssociationDonorTaxCertificateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationDonorTaxCertificate"/>.</summary>
public sealed class AssociationDonorTaxCertificateConfiguration : IEntityTypeConfiguration<AssociationDonorTaxCertificate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationDonorTaxCertificate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_donor_tax_certificates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.CertificateNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.TotalDeductibleAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.TotalNonDeductibleAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.HolderProtected).IsRequired();
        _ = builder.Property(e => e.CancellationReason).HasMaxLength(500);
        _ = builder.Property(e => e.CancelledAt).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.SequentialNumber }).IsUnique();
        _ = builder.HasIndex(e => e.DonorId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
