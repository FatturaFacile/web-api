// <copyright file="ItalianVatRegisterPrintConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ItalianVatRegisterPrint"/> to the Laravel table "it_vat_register_prints".
/// </summary>
public sealed class ItalianVatRegisterPrintConfiguration : IEntityTypeConfiguration<ItalianVatRegisterPrint>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianVatRegisterPrint> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("it_vat_register_prints");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SectionId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.PeriodFrom);
        _ = builder.Property(e => e.PeriodTo);
        _ = builder.Property(e => e.FirstProtocol);
        _ = builder.Property(e => e.LastProtocol);
        _ = builder.Property(e => e.EntriesCount);
        _ = builder.Property(e => e.PageFrom);
        _ = builder.Property(e => e.PageTo);
        _ = builder.Property(e => e.TotalTaxable).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalVat).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalDeductibleVat).HasPrecision(15, 2);
        _ = builder.Property(e => e.ContentHash).HasMaxLength(ItalianVatRegisterPrint.HashLength).IsRequired();
        _ = builder.Property(e => e.StampReference).HasMaxLength(ItalianVatRegisterPrint.StampMaxLength).IsRequired();
        _ = builder.Property(e => e.PrintedAt);
        _ = builder.Property(e => e.PrintedBy);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ItalianVatSection>().WithMany().HasForeignKey(e => e.SectionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SectionId, e.Year, e.LastProtocol }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.StampReference }).IsUnique();
    }
}
