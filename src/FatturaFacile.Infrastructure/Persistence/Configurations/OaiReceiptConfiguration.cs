// <copyright file="OaiReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OaiReceipt"/> to "oai_receipts".</summary>
public sealed class OaiReceiptConfiguration : IEntityTypeConfiguration<OaiReceipt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OaiReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("oai_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Kind).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.RemoteId).HasMaxLength(80);
        _ = builder.Property(e => e.FiscalId).HasMaxLength(40);
        _ = builder.Property(e => e.Type).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(60);
        _ = builder.Property(e => e.TotalAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ParentReceiptId).HasMaxLength(80);
        _ = builder.Property(e => e.StoreId).HasMaxLength(80);
        _ = builder.Property(e => e.CrId).HasMaxLength(80);
        _ = builder.Property(e => e.CashierId).HasMaxLength(80);
        _ = builder.Property(e => e.ErrorCode).HasMaxLength(60);
        _ = builder.Property(e => e.ErrorMessage).HasMaxLength(2000);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.Kind, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.Kind, e.RemoteId }).IsUnique();
    }
}
