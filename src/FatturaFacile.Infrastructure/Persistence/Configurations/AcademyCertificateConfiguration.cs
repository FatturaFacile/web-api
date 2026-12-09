// <copyright file="AcademyCertificateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AcademyCertificate"/> to the Laravel table "academy_certificates".
/// </summary>
public sealed class AcademyCertificateConfiguration : IEntityTypeConfiguration<AcademyCertificate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AcademyCertificate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("academy_certificates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.TrackId);
        _ = builder.Property(e => e.CertificateCode).HasMaxLength(AcademyCertificate.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.HolderName).HasMaxLength(AcademyCertificate.HolderNameMaxLength).IsRequired();
        _ = builder.Property(e => e.TotalXp);
        _ = builder.Property(e => e.IssuedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AcademyLearningTrack>().WithMany().HasForeignKey(e => e.TrackId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.CertificateCode).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.TrackId }).IsUnique();
    }
}
