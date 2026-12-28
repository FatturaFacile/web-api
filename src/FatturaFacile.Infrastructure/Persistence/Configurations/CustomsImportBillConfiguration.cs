// <copyright file="CustomsImportBillConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsImportBill"/> to the customs_import_bills table.</summary>
public sealed class CustomsImportBillConfiguration : IEntityTypeConfiguration<CustomsImportBill>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsImportBill> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_import_bills");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DeclarationId);
        _ = builder.Property(e => e.PassiveInvoiceId);
        _ = builder.Property(e => e.BillNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.BillDate);
        _ = builder.Property(e => e.BrokerInvoiceReference).HasMaxLength(50);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.CustomsValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.DutyAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.AncillaryCosts).HasPrecision(15, 2);
        _ = builder.Property(e => e.VatRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.ImportVatAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasOne<CustomsDeclaration>().WithMany().HasForeignKey(e => e.DeclarationId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<PassiveInvoice>().WithMany().HasForeignKey(e => e.PassiveInvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.BillNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.BillDate });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
