// <copyright file="ItalianVatRegisterEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ItalianVatRegisterEntry"/> to the Laravel table "it_vat_register_entries". The protocol is unique in a
/// sectional and year, deleted lines included.
/// </summary>
public sealed class ItalianVatRegisterEntryConfiguration : IEntityTypeConfiguration<ItalianVatRegisterEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianVatRegisterEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("it_vat_register_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SectionId);
        _ = builder.Property(e => e.RegisterType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.ProtocolNumber);
        _ = builder.Property(e => e.EntryDate);
        _ = builder.Property(e => e.DocumentDate);
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(50);
        _ = builder.Property(e => e.DocumentKind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DocumentTypeCode).HasMaxLength(4);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.CounterpartyName).HasMaxLength(200);
        _ = builder.Property(e => e.CounterpartyVat).HasMaxLength(30);
        _ = builder.Property(e => e.TaxableAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.VatRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.VatAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.VatNature).HasMaxLength(6);
        _ = builder.Property(e => e.GrossAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.DeductionPercentage).HasPrecision(5, 2);
        _ = builder.Property(e => e.DeductibleVat).HasPrecision(15, 2);
        _ = builder.Property(e => e.NonDeductibleVat).HasPrecision(15, 2);
        _ = builder.Property(e => e.NonDeductibleReason).HasMaxLength(20);
        _ = builder.Property(e => e.SourceType).HasMaxLength(40);
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.BranchId);
        _ = builder.Property(e => e.SeparateVatActivityArt36Id);
        _ = builder.Property(e => e.PrintId);
        _ = builder.Property(e => e.Notes);
        _ = builder.Ignore(e => e.IsLocked);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ItalianVatSection>().WithMany().HasForeignKey(e => e.SectionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ItalianVatRegisterPrint>().WithMany().HasForeignKey(e => e.PrintId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.SectionId, e.Year, e.ProtocolNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.RegisterType, e.EntryDate });
        _ = builder.HasIndex(e => new { e.SourceType, e.SourceId });
        _ = builder.HasIndex(e => e.ContactId);
    }
}
