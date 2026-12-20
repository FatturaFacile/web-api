// <copyright file="SelfInvoiceClassificationRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SelfInvoiceClassificationRule"/> to the self_invoice_classification_rules table.</summary>
public sealed class SelfInvoiceClassificationRuleConfiguration : IEntityTypeConfiguration<SelfInvoiceClassificationRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SelfInvoiceClassificationRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("self_invoice_classification_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.DocumentType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.SupplierRegion).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.SupplierCountryCode).HasMaxLength(2);
        _ = builder.Property(e => e.TransactionNature).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SourceVatNaturePrefix).HasMaxLength(10);
        _ = builder.Property(e => e.DefaultVatRate).HasPrecision(7, 2);
        _ = builder.Property(e => e.DefaultVatNature).HasMaxLength(10);
        _ = builder.Property(e => e.DefaultDeductibilityPercent).HasPrecision(7, 2);
        _ = builder.Property(e => e.SoggettoEmittente).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.LegalReference).HasMaxLength(190);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
    }
}
