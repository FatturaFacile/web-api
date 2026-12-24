// <copyright file="SelfInvoiceSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SelfInvoiceSetting"/> to the self_invoice_settings table.</summary>
public sealed class SelfInvoiceSettingConfiguration : IEntityTypeConfiguration<SelfInvoiceSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SelfInvoiceSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("self_invoice_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AutoGenerateMode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AutoPostVatRegisters);
        _ = builder.Property(e => e.AutoPostJournal);
        _ = builder.Property(e => e.SalesVatSectionCode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PurchaseVatSectionCode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.NumberingPrefix).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.NumberingPadding);
        _ = builder.Property(e => e.DefaultRecipientCode).HasMaxLength(7).IsRequired();
        _ = builder.Property(e => e.UseTenantSdiCode);
        _ = builder.Property(e => e.SignatureFormat).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ClearingAccountId);
        _ = builder.Property(e => e.NonDeductibleAccountId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId).IsUnique().HasFilter("deleted_at IS NULL").HasDatabaseName("sis_tenant_uq");
    }
}
