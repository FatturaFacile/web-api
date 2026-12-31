// <copyright file="CustomsGatewayMessageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsGatewayMessage"/> to the customs_gateway_messages table.</summary>
public sealed class CustomsGatewayMessageConfiguration : IEntityTypeConfiguration<CustomsGatewayMessage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsGatewayMessage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_gateway_messages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DeclarationId);
        _ = builder.Property(e => e.Direction).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Gateway).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.MessageType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Content).IsRequired();
        _ = builder.Property(e => e.Sha256).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Outcome).HasMaxLength(10);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CustomsDeclaration>().WithMany().HasForeignKey(e => e.DeclarationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.DeclarationId, e.CreatedAt });
    }
}
