// <copyright file="ChildcareChildDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Childcare;

/// <summary>Maps <see cref="ChildcareChildDocument"/> to the cc_child_documents table.</summary>
public sealed class ChildcareChildDocumentConfiguration : IEntityTypeConfiguration<ChildcareChildDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChildcareChildDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cc_child_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(15).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.FilePath).HasMaxLength(500);
        _ = builder.Property(e => e.MimeType).HasMaxLength(100);
        _ = builder.Property(e => e.FileHash).HasMaxLength(64);
        _ = builder.HasOne<ChildcareChild>().WithMany().HasForeignKey(e => e.ChildId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ChildcareDocumentRequirement>().WithMany().HasForeignKey(e => e.RequirementId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.SignedByContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.ChildId });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
