// <copyright file="CustomsOriginCertificateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsOriginCertificate"/> to the customs_origin_certificates table.</summary>
public sealed class CustomsOriginCertificateConfiguration : IEntityTypeConfiguration<CustomsOriginCertificate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsOriginCertificate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_origin_certificates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CertificateType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.CertificateNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.DeclarationId);
        _ = builder.Property(e => e.FreeTradeAgreementId);
        _ = builder.Property(e => e.AgreementCode).HasMaxLength(255);
        _ = builder.Property(e => e.ExporterName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ExporterAddress);
        _ = builder.Property(e => e.ExporterCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.ExporterIdentifier).HasMaxLength(50);
        _ = builder.Property(e => e.ConsigneeName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ConsigneeAddress);
        _ = builder.Property(e => e.ConsigneeCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.OriginCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.DestinationCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.TransportDetails).HasMaxLength(2000);
        _ = builder.Property(e => e.Remarks).HasMaxLength(2000);
        _ = builder.Property(e => e.InvoiceNumber).HasMaxLength(255);
        _ = builder.Property(e => e.InvoiceDate);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.IssuingAuthority).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.IssuingPlace).HasMaxLength(120);
        _ = builder.Property(e => e.IssuedOn);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidUntil);
        _ = builder.Property(e => e.Evaluation);
        _ = builder.Property(e => e.CancelledAt);
        _ = builder.Property(e => e.CancellationReason).HasMaxLength(2000);
        _ = builder.Property(e => e.ReplacesId);
        _ = builder.Property(e => e.ReplacedById);
        _ = builder.HasIndex(e => new { e.TenantId, e.CertificateNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.ValidUntil });
        _ = builder.HasIndex(e => new { e.TenantId, e.InvoiceId, e.CertificateType });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
