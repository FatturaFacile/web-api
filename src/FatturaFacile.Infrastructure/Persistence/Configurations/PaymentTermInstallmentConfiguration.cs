// <copyright file="PaymentTermInstallmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PaymentTermInstallment"/> to "payment_term_installments".
/// </summary>
public sealed class PaymentTermInstallmentConfiguration : IEntityTypeConfiguration<PaymentTermInstallment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PaymentTermInstallment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payment_term_installments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.PaymentTermId).IsRequired();
        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.Sequence);
        _ = builder.Property(i => i.Percent).HasPrecision(5, 2);
        _ = builder.Property(i => i.Days);

        _ = builder.HasOne<PaymentTerm>().WithMany().HasForeignKey(i => i.PaymentTermId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => i.PaymentTermId);
    }
}
