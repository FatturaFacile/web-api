// <copyright file="OaiWebhookEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OaiWebhookEvent"/> to "oai_webhook_events".</summary>
public sealed class OaiWebhookEventConfiguration : IEntityTypeConfiguration<OaiWebhookEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OaiWebhookEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("oai_webhook_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.DedupKey).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Event).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Resource).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RemoteId).HasMaxLength(100);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ErrorMessage).HasMaxLength(400);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.DedupKey).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.ReceivedAt });
    }
}
