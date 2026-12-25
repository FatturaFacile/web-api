// <copyright file="RecipientProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.WithholdingRecipients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RecipientProfile"/> to the fiscal_recipient_profiles table.</summary>
public sealed class RecipientProfileConfiguration : IEntityTypeConfiguration<RecipientProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RecipientProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fiscal_recipient_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.DisplayName).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Regime).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.TaxCode).HasMaxLength(20);
        _ = builder.Property(e => e.VatNumber).HasMaxLength(20);
        _ = builder.Property(e => e.AvsNumber).HasMaxLength(20);
        _ = builder.Property(e => e.BirthDate);
        _ = builder.Property(e => e.CountryOfResidence).HasMaxLength(2);
        _ = builder.Property(e => e.Canton).HasMaxLength(2);
        _ = builder.Property(e => e.EnasarcoMandate).HasMaxLength(10);
        _ = builder.Property(e => e.FirrEnabled);
        _ = builder.Property(e => e.IsCulturalSector);
        _ = builder.Property(e => e.ActivityType).HasMaxLength(20);
        _ = builder.Property(e => e.CuCausal).HasMaxLength(3);
        _ = builder.Property(e => e.ThirdPartyYtdIncome).HasPrecision(14, 2);
        _ = builder.Property(e => e.ThirdPartyIncomeYear);
        _ = builder.Property(e => e.ThirdPartyDeclaredOn);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.LastPostedAt);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.Regime });
        _ = builder.HasIndex(e => new { e.TenantId, e.Jurisdiction });
        _ = builder.HasIndex(e => new { e.TenantId, e.TaxCode });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ContactId).OnDelete(DeleteBehavior.SetNull);
    }
}
