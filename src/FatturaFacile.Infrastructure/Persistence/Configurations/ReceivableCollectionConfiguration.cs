// <copyright file="ReceivableCollectionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the table of the expected collections.</summary>
public sealed class ReceivableCollectionConfiguration : IEntityTypeConfiguration<ReceivableCollection>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReceivableCollection> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("receivable_collections");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.CompanyId);
        _ = builder.Property(c => c.PaymentMethod).HasMaxLength(30).IsRequired();
        _ = builder.Property(c => c.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(c => c.AgingBucket).HasMaxLength(20).IsRequired();
        _ = builder.Property(c => c.ExpectedAmount).HasPrecision(15, 2);
        _ = builder.Property(c => c.CollectedAmount).HasPrecision(15, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.TenantId, c.Status, c.DueDate });
        _ = builder.HasIndex(c => c.CustomerId);
        _ = builder.HasIndex(c => c.InvoiceId);
    }
}
