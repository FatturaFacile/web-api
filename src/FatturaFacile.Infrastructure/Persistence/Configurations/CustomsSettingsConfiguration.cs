// <copyright file="CustomsSettingsConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsSettings"/> to the customs_settings table.</summary>
public sealed class CustomsSettingsConfiguration : IEntityTypeConfiguration<CustomsSettings>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsSettings> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AutoRetrieve);
        _ = builder.Property(e => e.TraderIdentificationNumber).HasMaxLength(17);
        _ = builder.Property(e => e.DeclarantNumber);
        _ = builder.Property(e => e.DeclarantName).HasMaxLength(35);
        _ = builder.Property(e => e.DeclarantStreet).HasMaxLength(35);
        _ = builder.Property(e => e.DeclarantPostalCode).HasMaxLength(9);
        _ = builder.Property(e => e.DeclarantCity).HasMaxLength(35);
        _ = builder.Property(e => e.DeclarantCountry).HasMaxLength(2);
        _ = builder.Property(e => e.CustomsAccount).HasMaxLength(8);
        _ = builder.Property(e => e.VatAccount).HasMaxLength(8);
        _ = builder.Property(e => e.VatNumber).HasMaxLength(12);
        _ = builder.Property(e => e.ReceiptRole);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(e => e.DutyExpenseAccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(e => e.CustomsPayableAccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(e => e.ImportVatAccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => e.TenantId).IsUnique();
    }
}
