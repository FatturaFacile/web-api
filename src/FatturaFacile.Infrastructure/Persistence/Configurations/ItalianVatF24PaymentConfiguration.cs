// <copyright file="ItalianVatF24PaymentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ItalianVatF24Payment"/> to the Laravel table "it_f24_payments".
/// </summary>
public sealed class ItalianVatF24PaymentConfiguration : IEntityTypeConfiguration<ItalianVatF24Payment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianVatF24Payment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("it_f24_payments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Month);
        _ = builder.Property(e => e.TaxCode).HasMaxLength(ItalianVatF24Payment.TaxCodeMaxLength).IsRequired();
        _ = builder.Property(e => e.AmountDue).HasPrecision(15, 2);
        _ = builder.Property(e => e.AmountPaid).HasPrecision(15, 2);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.PaidAt);
        _ = builder.Property(e => e.Reference).HasColumnName("f24_reference").HasMaxLength(ItalianVatF24Payment.ReferenceMaxLength);
        _ = builder.Property(e => e.WithholdingSettlementId);
        _ = builder.Property(e => e.Status).HasMaxLength(ItalianVatF24Payment.StatusMaxLength).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Year, e.Month, e.TaxCode }).IsUnique();
        _ = builder.HasIndex(e => e.WithholdingSettlementId);
    }
}
