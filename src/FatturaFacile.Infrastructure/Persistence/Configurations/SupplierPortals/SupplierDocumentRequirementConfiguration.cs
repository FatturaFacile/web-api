// <copyright file="SupplierDocumentRequirementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierDocumentRequirement"/> to "sp_document_requirements".</summary>
public sealed class SupplierDocumentRequirementConfiguration : IEntityTypeConfiguration<SupplierDocumentRequirement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierDocumentRequirement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_document_requirements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Country).HasMaxLength(2);
        _ = builder.Property(e => e.IsMandatory);
        _ = builder.Property(e => e.RequiresExpiry);
        _ = builder.Property(e => e.ValidityDays);
        _ = builder.Property(e => e.AlertDays);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.Property(e => e.Criticality).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SupplierCategoryId);
        _ = builder.Property(e => e.LegalReference).HasMaxLength(255);
        _ = builder.Property(e => e.IssuingAuthority).HasMaxLength(150);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
