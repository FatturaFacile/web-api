// <copyright file="PassiveInvoiceLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PassiveInvoiceLine"/> to "passive_invoice_lines". The cost account and the asset category have no foreign
/// key: those tables are owned by other slices.
/// </summary>
public sealed class PassiveInvoiceLineConfiguration : IEntityTypeConfiguration<PassiveInvoiceLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PassiveInvoiceLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("passive_invoice_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.PassiveInvoiceId).IsRequired();
        _ = builder.Property(l => l.LineNumber);
        _ = builder.Property(l => l.Description).IsRequired();
        _ = builder.Property(l => l.Quantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitOfMeasure).HasMaxLength(50);
        _ = builder.Property(l => l.UnitPrice).HasPrecision(18, 8);
        _ = builder.Property(l => l.LineTotal).HasPrecision(18, 2);
        _ = builder.Property(l => l.TaxRate).HasPrecision(7, 2);
        _ = builder.Property(l => l.VatNature).HasMaxLength(10);
        _ = builder.Property(l => l.CostAccountId);
        _ = builder.Property(l => l.CostAccountSource).HasMaxLength(20);
        _ = builder.Property(l => l.IsCapitalAsset);
        _ = builder.Property(l => l.AssetCategoryId);
        _ = builder.Property(l => l.CompetenceStartDate);
        _ = builder.Property(l => l.CompetenceEndDate);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PassiveInvoice>().WithMany().HasForeignKey(l => l.PassiveInvoiceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => l.PassiveInvoiceId);
    }
}
