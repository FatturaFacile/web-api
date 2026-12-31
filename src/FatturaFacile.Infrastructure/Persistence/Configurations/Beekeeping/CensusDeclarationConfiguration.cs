// <copyright file="CensusDeclarationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Beekeeping;

/// <summary>Maps <see cref="CensusDeclaration"/> to the bee_census_declarations table.</summary>
public sealed class CensusDeclarationConfiguration : IEntityTypeConfiguration<CensusDeclaration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CensusDeclaration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bee_census_declarations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SnapshotJson).HasColumnName("snapshot").IsRequired();
        _ = builder.Property(e => e.SubmissionReference).HasMaxLength(80);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CensusYear, e.Country }).IsUnique();
    }
}
