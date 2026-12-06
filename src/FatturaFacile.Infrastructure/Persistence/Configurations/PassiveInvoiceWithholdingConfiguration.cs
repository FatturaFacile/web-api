// <copyright file="PassiveInvoiceWithholdingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PassiveInvoiceWithholding"/> to "passive_invoice_withholdings".
/// </summary>
public sealed class PassiveInvoiceWithholdingConfiguration : IEntityTypeConfiguration<PassiveInvoiceWithholding>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PassiveInvoiceWithholding> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("passive_invoice_withholdings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(w => w.TenantId);
        _ = builder.Property(w => w.PassiveInvoiceId).IsRequired();
        _ = builder.Property(w => w.SupplierId).IsRequired();
        _ = builder.Property(w => w.Type).HasMaxLength(10).IsRequired();
        _ = builder.Property(w => w.Reason).HasMaxLength(2);
        _ = builder.Property(w => w.Rate).HasPrecision(7, 2);
        _ = builder.Property(w => w.TaxableAmount).HasPrecision(18, 2);
        _ = builder.Property(w => w.Amount).HasPrecision(18, 2);
        _ = builder.Property(w => w.WithheldYear);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(w => w.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(w => w.SupplierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PassiveInvoice>().WithMany().HasForeignKey(w => w.PassiveInvoiceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(w => w.PassiveInvoiceId);
    }
}
