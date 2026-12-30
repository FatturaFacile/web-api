// <copyright file="AssociationEnrolmentUploadConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationEnrolmentUpload"/> to the assoc_enrolment_uploads table.
/// </summary>
public sealed class AssociationEnrolmentUploadConfiguration : IEntityTypeConfiguration<AssociationEnrolmentUpload>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationEnrolmentUpload> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_enrolment_uploads");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Path).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.MimeType).HasMaxLength(120);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationEnrolmentApplication>().WithMany().HasForeignKey(e => e.ApplicationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationEnrolmentFormDocument>().WithMany().HasForeignKey(e => e.FormDocumentId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.ApplicationId });
    }
}
