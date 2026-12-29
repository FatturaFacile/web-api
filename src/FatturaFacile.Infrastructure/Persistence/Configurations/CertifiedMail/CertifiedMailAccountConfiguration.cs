// <copyright file="CertifiedMailAccountConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.CertifiedMail;

/// <summary>
/// Maps <see cref="CertifiedMailAccount"/> to the certified_mail_accounts table.
/// </summary>
public sealed class CertifiedMailAccountConfiguration : IEntityTypeConfiguration<CertifiedMailAccount>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CertifiedMailAccount> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("certified_mail_accounts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Name).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.ProviderType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Preset).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Address).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.ImapHost).HasMaxLength(190);
        _ = builder.Property(e => e.ImapEncryption).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.SmtpHost).HasMaxLength(190);
        _ = builder.Property(e => e.SmtpEncryption).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Username).HasMaxLength(190);
        _ = builder.Property(e => e.ApiBaseUrl).HasMaxLength(255);
        _ = builder.Property(e => e.OrganizationCertificateSubject).HasMaxLength(255);
        _ = builder.Property(e => e.DefaultAssigneeRole).HasMaxLength(40);
        _ = builder.Property(e => e.ApiWatermark).HasMaxLength(255);
        _ = builder.Property(e => e.ConnectionStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LastError).HasMaxLength(190);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Address }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
