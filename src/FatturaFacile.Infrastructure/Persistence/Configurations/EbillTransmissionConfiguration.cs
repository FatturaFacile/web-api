// <copyright file="EbillTransmissionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SwissEbill;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EbillTransmission"/> to the Laravel table "ebill_transmissions".
/// </summary>
public sealed class EbillTransmissionConfiguration : IEntityTypeConfiguration<EbillTransmission>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EbillTransmission> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ebill_transmissions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.IssuerSettingId);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.IdempotencyKey).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.BillerId).HasMaxLength(17).IsRequired();
        _ = builder.Property(e => e.RecipientId).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.InvoiceAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.IdempotencyKey).IsUnique();
        _ = builder.HasIndex(e => e.IssuerSettingId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.InvoiceId });
    }
}
