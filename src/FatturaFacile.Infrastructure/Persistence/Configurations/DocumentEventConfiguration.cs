// <copyright file="DocumentEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DocumentEvent"/> to "document_events".
/// </summary>
public sealed class DocumentEventConfiguration : IEntityTypeConfiguration<DocumentEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DocumentEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("document_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EventableType).HasMaxLength(DocumentEvent.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.EventableId).IsRequired();
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.EventName).HasColumnName("event").HasMaxLength(DocumentEvent.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Payload);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.EventName);
        _ = builder.HasIndex(e => e.UserId);
        _ = builder.HasIndex(e => new { e.EventableType, e.EventableId });
    }
}
