// <copyright file="AssociationSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationSetting"/> to the assoc_settings table.
/// </summary>
public sealed class AssociationSettingConfiguration : IEntityTypeConfiguration<AssociationSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.CardPrefix).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ReceiptPrefix).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DefaultReceiptKind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.FeeReminderDaysJson).IsRequired();
        _ = builder.Property(e => e.RenewalReminderDaysJson).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2);
        _ = builder.Property(e => e.DonationReceiptPrefix).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.NetworkCode).HasMaxLength(40);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.CertificatePrefix).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TaxExemptReference).HasMaxLength(255);
        _ = builder.Property(e => e.EtsStatus).HasMaxLength(20);
        _ = builder.HasIndex(e => e.TenantId).IsUnique();
        _ = builder.HasIndex(e => e.NetworkCode).IsUnique();
    }
}
