// <copyright file="IntrastatDeclarationLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="IntrastatDeclarationLine"/> to the intrastat_declaration_lines table.</summary>
public sealed class IntrastatDeclarationLineConfiguration : IEntityTypeConfiguration<IntrastatDeclarationLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<IntrastatDeclarationLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("intrastat_declaration_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DeclarationId);
        _ = builder.Property(e => e.Section);
        _ = builder.Property(e => e.LineNumber);
        _ = builder.Property(e => e.PartnerCountryCode).HasMaxLength(2);
        _ = builder.Property(e => e.PartnerVatNumber).HasMaxLength(12);
        _ = builder.Property(e => e.AmountEur);
        _ = builder.Property(e => e.AmountCurrency);
        _ = builder.Property(e => e.TransactionNatureA).HasMaxLength(1);
        _ = builder.Property(e => e.TransactionNatureB).HasMaxLength(1);
        _ = builder.Property(e => e.Cn8Code).HasMaxLength(8);
        _ = builder.Property(e => e.NetMassKg);
        _ = builder.Property(e => e.SupplementaryUnits);
        _ = builder.Property(e => e.StatisticalValueEur);
        _ = builder.Property(e => e.DeliveryTerms).HasMaxLength(3);
        _ = builder.Property(e => e.TransportMode).HasMaxLength(1);
        _ = builder.Property(e => e.GoodsCountryCode).HasMaxLength(2);
        _ = builder.Property(e => e.OriginCountryCode).HasMaxLength(2);
        _ = builder.Property(e => e.ProvinceCode).HasMaxLength(2);
        _ = builder.Property(e => e.InvoiceNumber).HasMaxLength(15);
        _ = builder.Property(e => e.InvoiceDate);
        _ = builder.Property(e => e.ServiceCode).HasMaxLength(6);
        _ = builder.Property(e => e.SupplyMode).HasMaxLength(1);
        _ = builder.Property(e => e.PaymentMethod).HasMaxLength(1);
        _ = builder.Property(e => e.PaymentCountryCode).HasMaxLength(2);
        _ = builder.Property(e => e.CorrectedMonth);
        _ = builder.Property(e => e.CorrectedQuarter);
        _ = builder.Property(e => e.CorrectedYear);
        _ = builder.Property(e => e.Sign).HasMaxLength(1);
        _ = builder.Property(e => e.CorrectedCustomsSection).HasMaxLength(6);
        _ = builder.Property(e => e.CorrectedProtocolYear);
        _ = builder.Property(e => e.CorrectedProtocolNumber).HasMaxLength(6);
        _ = builder.Property(e => e.CorrectedLineNumber);
        _ = builder.Property(e => e.IsCancellation);
        _ = builder.Property(e => e.SourceDocuments);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<IntrastatDeclaration>().WithMany().HasForeignKey(e => e.DeclarationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.DeclarationId, e.Section, e.LineNumber });
    }
}
