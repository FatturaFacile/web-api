// <copyright file="SupplierDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SupplierDocument"/> to "supplier_documents".
/// </summary>
public sealed class SupplierDocumentConfiguration : IEntityTypeConfiguration<SupplierDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.SupplierId).IsRequired();
        _ = builder.Property(d => d.DocumentType).HasMaxLength(SupplierDocument.TypeMaxLength).IsRequired();
        _ = builder.Property(d => d.Reference).HasMaxLength(SupplierDocument.ReferenceMaxLength);
        _ = builder.Property(d => d.IssuedAt);
        _ = builder.Property(d => d.ExpiresAt);
        _ = builder.Property(d => d.IsMandatory);
        _ = builder.Property(d => d.AttachmentId);
        _ = builder.Property(d => d.Notes);
        _ = builder.Property(d => d.CountryCode).HasMaxLength(2);
        _ = builder.Property(d => d.IssuingAuthority).HasMaxLength(150);
        _ = builder.Property(d => d.IsBlocking);
        _ = builder.Property(d => d.VerificationStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(d => d.VerifiedBy);
        _ = builder.Property(d => d.VerifiedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Supplier>().WithMany().HasForeignKey(d => d.SupplierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(d => new { d.SupplierId, d.ExpiresAt });
    }
}
