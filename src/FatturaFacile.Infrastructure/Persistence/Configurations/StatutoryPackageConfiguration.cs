// <copyright file="StatutoryPackageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.StatutoryFinancials;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="StatutoryPackage"/> to "sfs_deposit_packages".</summary>
public sealed class StatutoryPackageConfiguration : IEntityTypeConfiguration<StatutoryPackage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StatutoryPackage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sfs_deposit_packages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.DossierId);
        _ = builder.Property(p => p.XbrlArtifactId);
        _ = builder.Property(p => p.ValidationReportJson);
        _ = builder.Property(p => p.ValidationStatus).HasMaxLength(16);
        _ = builder.Property(p => p.ManagementReportArtifactId);
        _ = builder.Property(p => p.ShareholdersMinutesArtifactId);
        _ = builder.Property(p => p.BoardMinutesArtifactId);
        _ = builder.Property(p => p.DossierArtifactId);
        _ = builder.Property(p => p.RatiosJson);
        _ = builder.Property(p => p.RatiosGeneratedAt);
        _ = builder.Property(p => p.ExportedAt);
        _ = builder.HasOne<StatutoryDossier>().WithMany().HasForeignKey(p => p.DossierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.TenantId, p.DossierId }).IsUnique();
    }
}
