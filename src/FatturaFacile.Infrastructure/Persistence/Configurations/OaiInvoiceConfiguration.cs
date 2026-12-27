// <copyright file="OaiInvoiceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OaiInvoice"/> to "oai_invoices".</summary>
public sealed class OaiInvoiceConfiguration : IEntityTypeConfiguration<OaiInvoice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OaiInvoice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("oai_invoices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.RemoteId).HasMaxLength(80);
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.State).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.ExternalStatus).HasMaxLength(30);
        _ = builder.Property(e => e.FiscalId).HasMaxLength(40);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(10);
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(60);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.TotalAmountExcludingTax).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalTaxAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalAmountIncludingTax).HasPrecision(15, 2);
        _ = builder.Property(e => e.TransmissionId).HasMaxLength(80);
        _ = builder.Property(e => e.LocalInvoiceId).HasMaxLength(40);
        _ = builder.Property(e => e.ErrorCode).HasMaxLength(60);
        _ = builder.Property(e => e.ErrorMessage).HasMaxLength(2000);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.Country, e.State });
        _ = builder.HasIndex(e => new { e.TenantId, e.State, e.NextAttemptAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.Country, e.RemoteId }).IsUnique();
    }
}
