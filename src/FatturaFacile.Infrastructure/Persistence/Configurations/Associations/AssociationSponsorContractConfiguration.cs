// <copyright file="AssociationSponsorContractConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationSponsorContract"/> to the assoc_sponsor_contracts table.
/// </summary>
public sealed class AssociationSponsorContractConfiguration : IEntityTypeConfiguration<AssociationSponsorContract>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationSponsorContract> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_sponsor_contracts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(14, 2);
        _ = builder.Property(e => e.Consideration).HasMaxLength(5000);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Disk).HasMaxLength(40);
        _ = builder.Property(e => e.Path).HasMaxLength(500);
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255);
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
