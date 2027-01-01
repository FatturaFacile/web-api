// <copyright file="SupplierOriginDocumentItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierCatalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierCatalogs;

/// <summary>
/// Mapping of <see cref="SupplierOriginDocumentItem"/>.
/// </summary>
public sealed class SupplierOriginDocumentItemConfiguration : IEntityTypeConfiguration<SupplierOriginDocumentItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierOriginDocumentItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sc_origin_document_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.HasIndex(e => new { e.TenantId, e.DocumentId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
