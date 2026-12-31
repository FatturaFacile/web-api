// <copyright file="OmniContactConsentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OmniContactConsent"/> to "omni_contact_consents".</summary>
public sealed class OmniContactConsentConfiguration : IEntityTypeConfiguration<OmniContactConsent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OmniContactConsent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("omni_contact_consents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.PhoneE164).HasMaxLength(43).IsRequired();
        _ = builder.Property(e => e.ChannelType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.UtilityOptIn);
        _ = builder.Property(e => e.MarketingOptIn);
        _ = builder.Property(e => e.OptedOutAt);
        _ = builder.Property(e => e.OptOutReason).HasMaxLength(255);
        _ = builder.Property(e => e.ConsentSource).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.RecordedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.PhoneE164, e.ChannelType }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId });
    }
}
