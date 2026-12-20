// <copyright file="ArubaWebhookLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ArubaWebhookLog"/> to the aruba_webhook_logs table.</summary>
public sealed class ArubaWebhookLogConfiguration : IEntityTypeConfiguration<ArubaWebhookLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ArubaWebhookLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("aruba_webhook_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Endpoint).HasMaxLength(40);
        _ = builder.Property(e => e.IdempotencyKey).HasMaxLength(64);
        _ = builder.Property(e => e.ArubaUsername).HasMaxLength(190);
        _ = builder.Property(e => e.Headers).HasConversion(ArubaJsonConversions.StringMapConverter, ArubaJsonConversions.StringMapComparer);
        _ = builder.Property(e => e.Payload);
        _ = builder.Property(e => e.SourceIp).HasMaxLength(64);
        _ = builder.Property(e => e.SignatureValid);
        _ = builder.Property(e => e.State).HasMaxLength(20);
        _ = builder.Property(e => e.Error);
        _ = builder.Property(e => e.ProcessedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.IdempotencyKey });
    }
}
