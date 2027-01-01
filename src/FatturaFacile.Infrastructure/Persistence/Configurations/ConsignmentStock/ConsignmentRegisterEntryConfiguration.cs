// <copyright file="ConsignmentRegisterEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ConsignmentStock;

/// <summary>
/// Mapping of <see cref="ConsignmentRegisterEntry"/>.
/// </summary>
public sealed class ConsignmentRegisterEntryConfiguration : IEntityTypeConfiguration<ConsignmentRegisterEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsignmentRegisterEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("consignment_stock_register_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MovementType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PartnerVatNumber).HasMaxLength(50);
        _ = builder.Property(e => e.PartnerCountry).HasMaxLength(2);
        _ = builder.Property(e => e.DdtNumber).HasMaxLength(60);
        _ = builder.Property(e => e.BatchOrSerialNumber).HasMaxLength(80);
        _ = builder.Property(e => e.InvoiceReference).HasMaxLength(60);
        _ = builder.Property(e => e.IntrastatSection).HasMaxLength(30);
        _ = builder.Property(e => e.FiscalNote).HasMaxLength(40);
        _ = builder.Property(e => e.QuantityLoaded).HasPrecision(16, 4);
        _ = builder.Property(e => e.QuantityUnloaded).HasPrecision(16, 4);
        _ = builder.Property(e => e.QuantityReturned).HasPrecision(16, 4);
        _ = builder.HasOne<ConsignmentAgreement>().WithMany().HasForeignKey(e => e.AgreementId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.EntryNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.EntryDate });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
