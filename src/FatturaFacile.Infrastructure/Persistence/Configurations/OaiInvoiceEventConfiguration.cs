// <copyright file="OaiInvoiceEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OaiInvoiceEvent"/> to "oai_invoice_events".</summary>
public sealed class OaiInvoiceEventConfiguration : IEntityTypeConfiguration<OaiInvoiceEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OaiInvoiceEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("oai_invoice_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Source).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.State).HasMaxLength(12);
        _ = builder.Property(e => e.ExternalStatus).HasMaxLength(30);
        _ = builder.Property(e => e.Message).HasMaxLength(2000);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<OaiInvoice>().WithMany().HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.InvoiceId, e.OccurredAt });
    }
}
