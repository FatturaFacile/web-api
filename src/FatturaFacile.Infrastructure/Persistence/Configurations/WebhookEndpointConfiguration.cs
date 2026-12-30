// <copyright file="WebhookEndpointConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WebhookEndpoint"/>.</summary>
public sealed class WebhookEndpointConfiguration : IEntityTypeConfiguration<WebhookEndpoint>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WebhookEndpoint> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("webhook_endpoints");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Url).HasMaxLength(2000).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(500);
        _ = builder.Property(e => e.Status).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Events).HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Property(e => e.PayloadVersion).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ProtectedSecret).IsRequired();
        _ = builder.Property(e => e.SecretHint).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.ProtectedPreviousSecret);
        _ = builder.Property(e => e.DisabledReason).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
