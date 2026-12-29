// <copyright file="AssociationMedicalCertificateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationMedicalCertificate"/> to the assoc_medical_certificates table.
/// </summary>
public sealed class AssociationMedicalCertificateConfiguration : IEntityTypeConfiguration<AssociationMedicalCertificate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationMedicalCertificate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_medical_certificates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Disk).HasMaxLength(30);
        _ = builder.Property(e => e.Path).HasMaxLength(500);
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255);
        _ = builder.Property(e => e.MimeType).HasMaxLength(120);
        _ = builder.Property(e => e.PhysicianProtected).HasColumnName("physician");
        _ = builder.Property(e => e.NotesProtected).HasColumnName("notes");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ExpiresOn });
        _ = builder.HasIndex(e => new { e.MemberId, e.Kind });
    }
}
