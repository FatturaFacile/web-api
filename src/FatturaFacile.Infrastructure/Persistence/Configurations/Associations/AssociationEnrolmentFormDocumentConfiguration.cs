// <copyright file="AssociationEnrolmentFormDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationEnrolmentFormDocument"/> to the assoc_enrolment_form_documents table.
/// </summary>
public sealed class AssociationEnrolmentFormDocumentConfiguration : IEntityTypeConfiguration<AssociationEnrolmentFormDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationEnrolmentFormDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_enrolment_form_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Mode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Path).HasMaxLength(500);
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationEnrolmentForm>().WithMany().HasForeignKey(e => e.FormId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.FormId });
    }
}
