// <copyright file="ItalianVatLipeCommunicationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ItalianVatLipeCommunication"/> to the Laravel table "it_lipe_communications".
/// </summary>
public sealed class ItalianVatLipeCommunicationConfiguration : IEntityTypeConfiguration<ItalianVatLipeCommunication>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ItalianVatLipeCommunication> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("it_lipe_communications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Quarter);
        _ = builder.Property(e => e.Status).HasMaxLength(ItalianVatLipeCommunication.StatusMaxLength).IsRequired();
        _ = builder.Property(e => e.SettlementIdsJson).HasColumnName("settlement_ids").IsRequired();
        _ = builder.Property(e => e.TotalsJson).HasColumnName("totals").IsRequired();
        _ = builder.Property(e => e.FileName).HasMaxLength(ItalianVatLipeCommunication.FileNameMaxLength);
        _ = builder.Property(e => e.XmlContent);
        _ = builder.Property(e => e.XsdErrorsJson).HasColumnName("xsd_errors").IsRequired();
        _ = builder.Property(e => e.ReconciliationStatus).HasMaxLength(ItalianVatLipeCommunication.StatusMaxLength).IsRequired();
        _ = builder.Property(e => e.ReconciliationJson).HasColumnName("reconciliation");
        _ = builder.Property(e => e.SignatureStatus).HasMaxLength(ItalianVatLipeCommunication.StatusMaxLength).IsRequired();
        _ = builder.Property(e => e.SignatureDigest).HasMaxLength(ItalianVatLipeCommunication.DigestLength);
        _ = builder.Property(e => e.SignerFingerprint).HasMaxLength(ItalianVatLipeCommunication.FingerprintMaxLength);
        _ = builder.Property(e => e.SignedAt);
        _ = builder.Property(e => e.TransmissionProtocol).HasMaxLength(ItalianVatLipeCommunication.ProtocolMaxLength);
        _ = builder.Property(e => e.TransmittedAt);
        _ = builder.Property(e => e.RejectionReason);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Year, e.Quarter }).IsUnique();
    }
}
