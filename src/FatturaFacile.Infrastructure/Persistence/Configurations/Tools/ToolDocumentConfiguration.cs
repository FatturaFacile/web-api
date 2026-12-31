// <copyright file="ToolDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Tools;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Tools;

/// <summary>Maps <see cref="ToolDocument"/>.</summary>
public sealed class ToolDocumentConfiguration : IEntityTypeConfiguration<ToolDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ToolDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tool_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.OwnerUserId);
        _ = builder.Property(e => e.Tool).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.SchemaVersion);
        _ = builder.Property(e => e.Payload).IsRequired();
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.OwnerUserId, e.Tool });
    }
}
