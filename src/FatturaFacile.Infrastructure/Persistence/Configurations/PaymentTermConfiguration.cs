// <copyright file="PaymentTermConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PaymentTerm"/> to "payment_terms".
/// </summary>
public sealed class PaymentTermConfiguration : IEntityTypeConfiguration<PaymentTerm>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PaymentTerm> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payment_terms");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.Code).HasMaxLength(PaymentTerm.CodeMaxLength).IsRequired();
        _ = builder.Property(t => t.Name).HasMaxLength(PaymentTerm.NameMaxLength).IsRequired();
        _ = builder.Property(t => t.Days);
        _ = builder.Property(t => t.EndOfMonth);
        _ = builder.Property(t => t.DiscountPercent).HasPrecision(5, 2);
        _ = builder.Property(t => t.DiscountDays);
        _ = builder.Property(t => t.SdiTermsCode).HasMaxLength(4);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => new { t.TenantId, t.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
