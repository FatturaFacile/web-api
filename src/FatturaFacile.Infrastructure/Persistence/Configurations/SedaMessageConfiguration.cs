// <copyright file="SedaMessageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SedaMessage"/> to the "seda_messages" table.</summary>
public sealed class SedaMessageConfiguration : IEntityTypeConfiguration<SedaMessage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SedaMessage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("seda_messages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MandateId);
        _ = builder.Property(e => e.Direction).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.MessageType).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Reference).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.ResponseCode).HasMaxLength(8);
        _ = builder.Property(e => e.Payload);
        _ = builder.Property(e => e.ProcessedAt);
        _ = builder.HasIndex(e => e.Reference);
        _ = builder.HasOne<SddMandate>().WithMany().HasForeignKey(e => e.MandateId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
