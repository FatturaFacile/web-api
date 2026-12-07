// <copyright file="UsTaxExemptionCertificateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="UsTaxExemptionCertificate"/> to the Laravel table "us_tax_exemption_certificates": the exemption certificates of the customers.
/// </summary>
public sealed class UsTaxExemptionCertificateConfiguration : IEntityTypeConfiguration<UsTaxExemptionCertificate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UsTaxExemptionCertificate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("us_tax_exemption_certificates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactId).IsRequired();
        _ = builder.Property(e => e.State).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.JurisdictionId);
        _ = builder.Property(e => e.CertificateNumber).HasMaxLength(UsTaxExemptionCertificate.NumberMaxLength).IsRequired();
        _ = builder.Property(e => e.Reason).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.IssuedOn);
        _ = builder.Property(e => e.ExpiresOn);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Notes).HasMaxLength(UsTaxExemptionCertificate.NotesMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId });
    }
}
