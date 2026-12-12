// <copyright file="OpenBankingConsentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="OpenBankingConsent"/> to the Laravel table "open_banking_consents".
/// </summary>
public sealed class OpenBankingConsentConfiguration : IEntityTypeConfiguration<OpenBankingConsent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OpenBankingConsent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("open_banking_consents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Driver).HasMaxLength(OpenBankingConsent.DriverMaxLength).IsRequired();
        _ = builder.Property(e => e.Iban).HasMaxLength(34).IsRequired();
        _ = builder.Property(e => e.ExternalConsentId).HasMaxLength(OpenBankingConsent.ExternalIdMaxLength).IsRequired();
        _ = builder.Property(e => e.AccessToken);
        _ = builder.Property(e => e.Status).HasMaxLength(OpenBankingConsent.StatusMaxLength).IsRequired();
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
