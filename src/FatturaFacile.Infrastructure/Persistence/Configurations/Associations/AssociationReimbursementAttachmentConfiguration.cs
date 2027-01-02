// <copyright file="AssociationReimbursementAttachmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationReimbursementAttachment"/> to the "assoc_reimbursement_attachments" table.</summary>
public sealed class AssociationReimbursementAttachmentConfiguration : IEntityTypeConfiguration<AssociationReimbursementAttachment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationReimbursementAttachment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_reimbursement_attachments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Path).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.MimeType).HasMaxLength(120);
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasOne<AssociationReimbursement>().WithMany().HasForeignKey(e => e.ReimbursementId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
