// <copyright file="DeliveryLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DeliveryLog"/> to "delivery_logs".</summary>
public sealed class DeliveryLogConfiguration : IEntityTypeConfiguration<DeliveryLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DeliveryLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("delivery_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Driver).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DocumentType).HasMaxLength(20);
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.Recipient).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ProviderReference).HasMaxLength(255);
        _ = builder.Property(e => e.Error).HasMaxLength(1000);
        _ = builder.Property(e => e.SentBy);
        _ = builder.Property(e => e.MessageType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Subject).HasMaxLength(255);
        _ = builder.Property(e => e.TemplateCode).HasMaxLength(100);
        _ = builder.Property(e => e.Locale).HasMaxLength(10);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CreatedAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.DocumentId });
    }
}
