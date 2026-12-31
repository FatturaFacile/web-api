// <copyright file="AssociationMemberDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationMemberDocument"/> to the assoc_member_documents table.
/// </summary>
public sealed class AssociationMemberDocumentConfiguration : IEntityTypeConfiguration<AssociationMemberDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationMemberDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_member_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Path).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.MimeType).HasMaxLength(120);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.MemberId);
    }
}
