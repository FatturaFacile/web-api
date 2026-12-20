// <copyright file="SelfInvoiceSdiLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SelfInvoiceSdiLog"/> to the self_invoice_sdi_logs table.</summary>
public sealed class SelfInvoiceSdiLogConfiguration : IEntityTypeConfiguration<SelfInvoiceSdiLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SelfInvoiceSdiLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("self_invoice_sdi_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SelfInvoiceId);
        _ = builder.Property(e => e.EventType).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.FromStatus).HasMaxLength(30);
        _ = builder.Property(e => e.ToStatus).HasMaxLength(30);
        _ = builder.Property(e => e.SdiIdentificativo).HasMaxLength(100);
        _ = builder.Property(e => e.SdiFilename).HasMaxLength(150);
        _ = builder.Property(e => e.ErrorCode).HasMaxLength(50);
        _ = builder.Property(e => e.ErrorDescription);
        _ = builder.Property(e => e.RawPayload);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SelfInvoice>().WithMany().HasForeignKey(e => e.SelfInvoiceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.SelfInvoiceId);
    }
}
