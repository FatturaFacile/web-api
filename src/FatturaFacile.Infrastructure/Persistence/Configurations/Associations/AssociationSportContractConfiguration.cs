// <copyright file="AssociationSportContractConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationSportContract"/> to the assoc_sport_contracts table.
/// </summary>
public sealed class AssociationSportContractConfiguration : IEntityTypeConfiguration<AssociationSportContract>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationSportContract> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_sport_contracts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Kind).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.AgreedAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.AgreedPeriod).HasMaxLength(20);
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Disk).HasMaxLength(40);
        _ = builder.Property(e => e.Path).HasMaxLength(500);
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255);
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
