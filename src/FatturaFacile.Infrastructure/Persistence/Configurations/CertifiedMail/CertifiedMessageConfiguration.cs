// <copyright file="CertifiedMessageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.CertifiedMail;

/// <summary>
/// Maps <see cref="CertifiedMessage"/> to the certified_messages table.
/// </summary>
public sealed class CertifiedMessageConfiguration : IEntityTypeConfiguration<CertifiedMessage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CertifiedMessage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("certified_messages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.MessageId).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.PecMessageId).HasMaxLength(500);
        _ = builder.Property(e => e.ThreadId).HasMaxLength(500);
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ProviderType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.FromAddress).HasMaxLength(190);
        _ = builder.Property(e => e.EmlPath).HasMaxLength(255);
        _ = builder.Property(e => e.EmlSha256).HasMaxLength(64);
        _ = builder.Property(e => e.PostacertPath).HasMaxLength(255);
        _ = builder.Property(e => e.PostacertSha256).HasMaxLength(64);
        _ = builder.Property(e => e.DaticertPath).HasMaxLength(255);
        _ = builder.Property(e => e.DaticertSha256).HasMaxLength(64);
        _ = builder.Property(e => e.SignaturePath).HasMaxLength(255);
        _ = builder.Property(e => e.SignatureSha256).HasMaxLength(64);
        _ = builder.Property(e => e.SignatureStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Language).HasMaxLength(8);
        _ = builder.Property(e => e.ActCategory).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.IssuingAuthority).HasMaxLength(255);
        _ = builder.Property(e => e.TaxId).HasMaxLength(40);
        _ = builder.Property(e => e.CaseReference).HasMaxLength(120);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.LinkMethod).HasMaxLength(20);
        _ = builder.Property(e => e.TriageStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AssignedRole).HasMaxLength(40);
        _ = builder.Property(e => e.UrgencyLevel).HasMaxLength(20);
        _ = builder.Property(e => e.ReceiptStatus).HasMaxLength(40);
        _ = builder.Property(e => e.PreservationState).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PreservationHash).HasMaxLength(64);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.Confidence).HasPrecision(5, 4);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.HasOne<CertifiedMailAccount>().WithMany().HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AccountId, e.MessageId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ReceivedAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.TriageStatus });
    }
}
